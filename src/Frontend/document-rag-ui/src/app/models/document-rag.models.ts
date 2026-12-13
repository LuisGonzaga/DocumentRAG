export type DocumentStatusCode = number | string | null | undefined;

const DOCUMENT_STATUS_LABELS: Record<number, string> = {
  0: 'Uploaded',
  1: 'Extracting',
  2: 'Chunking',
  3: 'Embedding',
  4: 'Indexed',
  5: 'Failed',
};

export interface DocumentItem {
  id: string;
  fileName: string;
  contentType: string;
  fileSizeBytes: number;
  status?: number | string | null;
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
  cosineDistance?: number | null;
  similarityScore?: number | null;
}
