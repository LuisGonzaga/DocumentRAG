import { Component, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DocumentRagApiService } from './services/document-rag-api.service';
import { DocumentItem } from './models/document-rag.models';
import { DecimalPipe } from '@angular/common';

export type TabKey = 'questions' | 'sources';

export interface SearchChunkResult {
  chunkId: string;
  documentId: string;
  fileName: string;
  pageNumber?: number;
  chunkIndex?: number;
  content: string;
  cosineDistance?: number;
  similarityScore?: number;
}

export interface ChatTurn {
  role: 'user' | 'assistant';
  text: string;
  timestamp?: string;
  citations?: string[];
  chunks?: SearchChunkResult[];
}

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [FormsModule, DecimalPipe],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  private readonly api = inject(DocumentRagApiService);

  activeTab: TabKey = 'questions';
  question = '';

  readonly messages = signal<ChatTurn[]>([
    // {
    // role: 'user',
    // text: 'What is the refund policy?',
    // timestamp: '14/12/2026, 00:38:00',
    // },
    // {
    // role: 'assistant',
    // text: 'According to the documents, the refund policy allows returns within 30 days...',
    // citations: ['Source 1', 'Source 3'],
    // },
  ]);

  readonly documents = signal<DocumentItem[]>([]);
  readonly loading = signal(false);
  readonly uploading = signal(false);

  readonly selectedDocument = signal<DocumentItem | null>(null);
  readonly previewDoc = this.selectedDocument;
  readonly documentText = signal<string>('');
  readonly loadingText = signal(false);
  readonly searching = signal(false);
  readonly allowedFileTypes = ['PDF', 'TXT', 'MD', 'DOCX'];
  readonly allowedFileTypesHint = `Allowed file types: ${this.allowedFileTypes.join(', ')}`;

  constructor() {
    this.loadDocuments();
  }

  setTab(tab: TabKey): void {
    this.activeTab = tab;
    if (tab === 'sources') {
      this.loadDocuments();
    } else {
      this.closePreview();
    }
  }

  private formatTimestamp(date: Date = new Date()): string {
    return date.toLocaleString('pt-PT', {
      year: 'numeric',
      month: '2-digit',
      day: '2-digit',
      hour: '2-digit',
      minute: '2-digit',
      second: '2-digit',
    });
  }

  sendQuestion(): void {
    const trimmed = this.question.trim();
    if (!trimmed || this.searching()) {
      return;
    }

    const timestamp = this.formatTimestamp();

    this.messages.update((current: ChatTurn[]) => [
      ...current,
      { role: 'user', text: trimmed, timestamp },
    ]);
    this.question = '';
    this.searching.set(true);

    this.api.search({ query: trimmed, topK: 5 }).subscribe({
      next: (response: unknown) => {
        const chunks: SearchChunkResult[] = this.normalizeSearchChunks(response);

        if (chunks.length === 0) {
          this.messages.update((current: ChatTurn[]) => [
            ...current,
            { role: 'assistant', text: 'No matching passages found in the indexed documents.' },
          ]);
          this.searching.set(false);
          return;
        }

        const text = chunks.map((c) => c.content.trim()).join('\n\n');
        const citations: string[] = Array.from(
          new Set(
            chunks.map((c) => (c.pageNumber ? `${c.fileName} (p. ${c.pageNumber})` : c.fileName)),
          ),
        );

        this.messages.update((current: ChatTurn[]) => [
          ...current,
          { role: 'assistant', text, citations, chunks },
        ]);
        this.searching.set(false);
      },
      error: () => {
        this.messages.update((current: ChatTurn[]) => [
          ...current,
          {
            role: 'assistant',
            text: 'Could not reach the search endpoint. Verify the backend is running.',
          },
        ]);
        this.searching.set(false);
      },
    });
  }

  getFileTypeBadge(fileName?: string | null): string {
    const ext = fileName?.split('.').pop()?.trim().toUpperCase();
    return ext && this.allowedFileTypes.includes(ext) ? ext : 'FILE';
  }

  private normalizeSearchChunks(response: unknown): SearchChunkResult[] {
    if (!Array.isArray(response) || response.length === 0) {
      return [];
    }

    const chunks = response as SearchChunkResult[];
    const meaningful = chunks.filter((c) => c.content && c.content.trim().length > 2);
    return meaningful.length > 0 ? meaningful : chunks;
  }

  private formatSearchResponse(response: unknown): { text: string; citations?: string[] } {
    if (!Array.isArray(response) || response.length === 0) {
      return { text: 'No matching passages found in the indexed documents.' };
    }

    const chunks = response as SearchChunkResult[];

    // Drop single-character or ultra-short noise chunks if longer passages exist
    const meaningful = chunks.filter((c) => c.content && c.content.trim().length > 2);
    const items = meaningful.length > 0 ? meaningful : chunks;

    const text = items.map((chunk) => chunk.content.trim()).join('\n\n---\n\n');

    const citations = Array.from(
      new Set(
        items.map((chunk) =>
          chunk.pageNumber ? `${chunk.fileName} (p. ${chunk.pageNumber})` : chunk.fileName,
        ),
      ),
    );

    return { text, citations };
  }

  loadDocuments(): void {
    this.loading.set(true);
    this.api.getDocuments().subscribe({
      next: (docs) => {
        this.documents.set(docs);
        this.loading.set(false);
      },
      error: () => {
        this.loading.set(false);
      },
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (!file || this.uploading()) {
      return;
    }

    this.uploading.set(true);
    this.api.uploadDocument(file).subscribe({
      next: () => {
        input.value = '';
        this.uploading.set(false);
        this.loadDocuments();
      },
      error: () => {
        input.value = '';
        this.uploading.set(false);
      },
    });
  }

  selectDocument(doc: DocumentItem): void {
    this.selectedDocument.set(doc);
    this.loadingText.set(false);

    const record = doc as DocumentItem & {
      content?: string;
      text?: string;
      originalText?: string;
      extractedText?: string;
    };

    const rawText = record.originalText ?? record.extractedText ?? record.content ?? record.text;

    this.documentText.set(
      rawText && rawText.trim().length > 0
        ? rawText
        : `No raw text field returned on "${doc.fileName}".`,
    );
  }

  closePreview(): void {
    this.selectedDocument.set(null);
    this.documentText.set('');
    this.loadingText.set(false);
  }

  isReady(status: unknown): boolean {
    return status === 4 || status === '4' || status === 'Indexed';
  }

  formatDocTitle(fileName: string): string {
    return fileName
      .replace(/\.(pdf|txt|md)$/i, '')
      .replace(/[_-]+/g, ' ')
      .replace(/\s+/g, ' ')
      .trim();
  }

  openSourceFromChunk(chunk: SearchChunkResult): void {
    this.setTab('sources');
    const match = this.documents().find(
      (d) => d.id === chunk.documentId || d.fileName === chunk.fileName,
    );
    if (match) {
      this.selectDocument(match);
    }
  }

  formatChunkContent(content: string): string {
    return content
      .replace(/\r\n/g, '\n')
      .replace(/([^\n])\n(?!\n)/g, '$1 ')
      .replace(/[ \t]{2,}/g, ' ')
      .trim();
  }
}
