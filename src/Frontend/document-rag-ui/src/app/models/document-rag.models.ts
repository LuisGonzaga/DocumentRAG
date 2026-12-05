export type DocumentStatus =
  | 'Uploaded'
  | 'Extracting'
  | 'Chunking'
  | 'Embedding'
  | 'Indexed'
  | 'Failed';

export interface DocumentItem {
  id: string;
  fileName: string;
  contentType: string;
  fileSizeBytes: number;
  status: DocumentStatus | string;
  createdAtUtc: string;
  processedAtUtc?: string | null;
  chunkCount: number;
  errorMessage?: string | null;
}

export interface SearchRequest {
  query: string;
  topK: number;
}

export interface SearchResultChunk {
  id: string;
  documentId: string;
  fileName: string;
  pageNumber?: number | null;
  chunkIndex: number;
  content: string;
  distance: number;
}