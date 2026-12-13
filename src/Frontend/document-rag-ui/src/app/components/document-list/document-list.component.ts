import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { finalize } from 'rxjs';
import { DocumentItem } from '../../models/document-rag.models';
import { DocumentRagApiService } from '../../services/document-rag-api.service';

export type DocumentStatusCode = number | string | null | undefined;

const DOCUMENT_STATUS_LABELS: Record<number, string> = {
  0: 'Uploaded',
  1: 'Extracting',
  2: 'Chunking',
  3: 'Embedding',
  4: 'Indexed',
  5: 'Failed',
};

@Component({
  selector: 'app-document-list',
  standalone: true,
  imports: [DatePipe, DecimalPipe],
  templateUrl: './document-list.component.html',
  styleUrl: './document-list.component.scss',
})
export class DocumentListComponent implements OnInit {
  private readonly api = inject(DocumentRagApiService);

  readonly documents = signal<DocumentItem[]>([]);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);
  readonly allowedFileTypes = ['PDF', 'TXT', 'MD', 'DOCX'];
  readonly allowedFileTypesHint = `Allowed file types: ${this.allowedFileTypes.join(', ')}`;

  ngOnInit(): void {
    this.refresh();
  }

  refresh(): void {
    if (this.loading()) {
      return;
    }

    this.loading.set(true);
    this.error.set(null);

    this.api
      .getDocuments()
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (items) => {
          this.documents.set(items);
        },
        error: (err) => {
          this.error.set(err?.error?.message ?? 'Failed to load documents.');
        },
      });
  }

  getFileTypeBadge(fileName?: string | null): string {
    const ext = fileName?.split('.').pop()?.trim().toUpperCase();
    return ext && this.allowedFileTypes.includes(ext) ? ext : 'FILE';
  }

  protected getStatusLabel(status: DocumentStatusCode): string {
    if (typeof status === 'number') {
      return DOCUMENT_STATUS_LABELS[status] ?? 'Unknown';
    }

    if (typeof status === 'string' && status.trim().length > 0) {
      const trimmed = status.trim();
      const numeric = Number(trimmed);
      if (!Number.isNaN(numeric)) {
        return DOCUMENT_STATUS_LABELS[numeric] ?? 'Unknown';
      }
      return trimmed;
    }

    return 'Unknown';
  }
}
