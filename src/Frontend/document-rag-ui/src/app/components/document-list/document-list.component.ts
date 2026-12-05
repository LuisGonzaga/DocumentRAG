import { Component, inject, OnInit, signal } from '@angular/core';
import { DatePipe, DecimalPipe } from '@angular/common';
import { finalize } from 'rxjs';
import { DocumentItem } from '../../models/document-rag.models';
import { DocumentRagApiService } from '../../services/document-rag-api.service';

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
}