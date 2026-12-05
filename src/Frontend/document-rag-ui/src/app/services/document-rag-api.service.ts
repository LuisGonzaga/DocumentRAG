import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../environments/environment';
import {
  DocumentItem,
  SearchRequest,
  SearchResultChunk,
} from '../models/document-rag.models';

@Injectable({ providedIn: 'root' })
export class DocumentRagApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiBaseUrl.replace(/\/+$/, '');

  getDocuments(): Observable<DocumentItem[]> {
    return this.http.get<DocumentItem[]>(`${this.baseUrl}/api/documents`);
  }

  uploadDocument(file: File): Observable<unknown> {
    const formData = new FormData();
    formData.append('file', file, file.name);
    return this.http.post(`${this.baseUrl}/api/documents`, formData);
  }

  search(request: SearchRequest): Observable<SearchResultChunk[]> {
    return this.http.post<SearchResultChunk[]>(`${this.baseUrl}/api/search`, request);
  }
}