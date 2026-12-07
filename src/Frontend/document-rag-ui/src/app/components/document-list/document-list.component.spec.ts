import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideZonelessChangeDetection } from '@angular/core';
import { of, throwError } from 'rxjs';
import { vi } from 'vitest';
import { DocumentListComponent } from './document-list.component';
import { DocumentRagApiService } from '../../services/document-rag-api.service';
import { DocumentItem } from '../../models/document-rag.models';

describe('DocumentListComponent', () => {
  let fixture: ComponentFixture<DocumentListComponent>;
  let component: DocumentListComponent;
  let apiMock: { getDocuments: ReturnType<typeof vi.fn> };

  const mockDocuments = [
    { id: '1', fileName: 'uploaded.pdf', status: 0, chunkCount: 0 },
    { id: '2', fileName: 'embedding.txt', status: 3, chunkCount: 45 },
    { id: '3', fileName: 'indexed.pdf', status: 4, chunkCount: 320 },
    { id: '4', fileName: 'failed.pdf', status: 5, chunkCount: 0 },
  ] as DocumentItem[];

  beforeEach(async () => {
    apiMock = {
      getDocuments: vi.fn().mockReturnValue(of(mockDocuments)),
    };

    await TestBed.configureTestingModule({
      imports: [DocumentListComponent],
      providers: [
        provideZonelessChangeDetection(),
        { provide: DocumentRagApiService, useValue: apiMock },
      ],
    }).compileComponents();

    fixture = TestBed.createComponent(DocumentListComponent);
    component = fixture.componentInstance;
  });

  it('should create and load documents on init', async () => {
    fixture.detectChanges();
    await fixture.whenStable();

    expect(component).toBeTruthy();
    expect(apiMock.getDocuments).toHaveBeenCalledTimes(1);
    expect(component.documents().length).toBe(4);
    expect(component.loading()).toBe(false);
    expect(component.error()).toBeNull();
  });

  it('should render mapped status labels in the template', async () => {
    fixture.detectChanges();
    await fixture.whenStable();
    fixture.detectChanges();

    const text = fixture.nativeElement.textContent as string;
    expect(text).toContain('Uploaded');
    expect(text).toContain('Embedding');
    expect(text).toContain('Indexed');
    expect(text).toContain('Failed');
  });

  it('should map numeric, numeric-string, string, and unknown status codes accurately', () => {
    const getStatusLabel = (
      component as unknown as { getStatusLabel: (s: unknown) => string }
    ).getStatusLabel.bind(component);

    expect(getStatusLabel(0)).toBe('Uploaded');
    expect(getStatusLabel(1)).toBe('Extracting');
    expect(getStatusLabel(2)).toBe('Chunking');
    expect(getStatusLabel(3)).toBe('Embedding');
    expect(getStatusLabel(4)).toBe('Indexed');
    expect(getStatusLabel(5)).toBe('Failed');
    expect(getStatusLabel('4')).toBe('Indexed');
    expect(getStatusLabel('Indexed')).toBe('Indexed');
    expect(getStatusLabel(99)).toBe('Unknown');
    expect(getStatusLabel(null)).toBe('Unknown');
    expect(getStatusLabel(undefined)).toBe('Unknown');
  });

  it('should set error signal when getDocuments fails', async () => {
    apiMock.getDocuments.mockReturnValue(
      throwError(() => ({ error: { message: 'Database unavailable' } }))
    );

    fixture.detectChanges();
    await fixture.whenStable();

    expect(component.error()).toBe('Database unavailable');
    expect(component.loading()).toBe(false);
  });
});