import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideZonelessChangeDetection } from '@angular/core';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { SemanticSearchComponent } from './semantic-search.component';
import { DocumentRagApiService } from '../../services/document-rag-api.service';
import { SearchResultChunk } from '../../models/document-rag.models';

describe('SemanticSearchComponent', () => {
  let fixture: ComponentFixture<SemanticSearchComponent>;
  let component: SemanticSearchComponent;
  let apiMock: { search: ReturnType<typeof vi.fn> };

  const mockResults = [
    {
      documentId: '28837d4f-fc93-4c33-ac86-9fd91991ef14',
      fileName: 'views_from_the_real_world_-_gurdjieff.pdf',
      pageNumber: 128,
      chunkIndex: 318,
      content: 'So there are many degrees of sleep and waking.',
      cosineDistance: 0.36787311960527935,
      similarityScore: 0.6321,
    } as SearchResultChunk,
  ];

  const inputEvent = (value: string): Event =>
    ({ target: { value } } as unknown as Event);

  const submitEvent = (): Event =>
    ({ preventDefault: vi.fn() } as unknown as Event);

  beforeEach(async () => {
    apiMock = {
      search: vi.fn().mockReturnValue(of(mockResults)),
    };

    await TestBed.configureTestingModule({
      imports: [SemanticSearchComponent],
      providers: [
        provideZonelessChangeDetection(),
        { provide: DocumentRagApiService, useValue: apiMock },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(SemanticSearchComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create the semantic search component', () => {
    expect(component).toBeTruthy();
  });

  it('should update query via onQueryInput and populate results on runSearch', async () => {
    component.onQueryInput(inputEvent('degrees of sleep and waking'));
    component.runSearch(submitEvent());

    await fixture.whenStable();
    fixture.detectChanges();

    expect(apiMock.search).toHaveBeenCalled();
    expect(component.results().length).toBe(1);

    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('views_from_the_real_world_-_gurdjieff.pdf');
    expect(text).toContain('0.3679');
  });

  it('should handle missing cosineDistance without throwing', () => {
    const describeDistance = (
      component as unknown as {
        describeDistance: (d: number | null | undefined) => string;
      }
    ).describeDistance.bind(component);

    expect(describeDistance(0.15)).toContain('0.1500');
    expect(describeDistance(0.36787)).toContain('0.3679');
    expect(describeDistance(null)).toBeTruthy();
    expect(describeDistance(undefined)).toBeTruthy();
  });

  it('should capture error message when runSearch fails', async () => {
    apiMock.search.mockReturnValue(
      throwError(() => ({ error: { message: 'Embedding service offline' } }))
    );

    component.onQueryInput(inputEvent('test query'));
    component.runSearch(submitEvent());

    await fixture.whenStable();
    fixture.detectChanges();

    expect(component.error()).toBe('Embedding service offline');
  });
});