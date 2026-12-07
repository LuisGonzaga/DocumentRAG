import { TestBed } from '@angular/core/testing';
import { provideZonelessChangeDetection } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { DocumentRagApiService } from './document-rag-api.service';
import { environment } from '../environments/environment';
import { DocumentItem, SearchResultChunk } from '../models/document-rag.models';

describe('DocumentRagApiService', () => {
  let service: DocumentRagApiService;
  let httpMock: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideZonelessChangeDetection(),
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });

    service = TestBed.inject(DocumentRagApiService);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('should fetch documents from the API', () => {
    const mockDocs = [
      { id: '1', fileName: 'doc.pdf', status: 4, chunkCount: 10 },
    ] as DocumentItem[];

    service.getDocuments().subscribe((docs) => {
      expect(docs).toEqual(mockDocs);
    });

    const req = httpMock.expectOne((r) => r.url.startsWith(`${environment.apiBaseUrl}/api/`));
    expect(req.request.method).toBe('GET');
    req.flush(mockDocs);
  });

  it('should return search results including cosineDistance', () => {
    const mockHits = [
      {
        documentId: 'd1',
        fileName: 'doc.pdf',
        pageNumber: 1,
        chunkIndex: 0,
        content: 'Sample text',
        cosineDistance: 0.25,
        similarityScore: 0.75,
      },
    ] as SearchResultChunk[];

    // Adjust to match your service.search(...) single-argument type (e.g. { query: 'sample', topK: 5 } or 'sample')
    service.search({ query: 'sample', topK: 5 } as never).subscribe((results) => {
      expect(results.length).toBe(1);
      expect(results[0].cosineDistance).toBe(0.25);
    });

    const req = httpMock.expectOne((r) => r.url.startsWith(`${environment.apiBaseUrl}/api/`));
    req.flush(mockHits);
  });
});