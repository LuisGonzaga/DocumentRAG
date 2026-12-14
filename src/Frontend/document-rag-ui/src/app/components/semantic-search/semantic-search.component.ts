import { Component, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { finalize } from 'rxjs';
import { SearchResultChunk } from '../../models/document-rag.models';
import { DocumentRagApiService } from '../../services/document-rag-api.service';

export type DocumentStatusCode = number | string | null | undefined;

const STATUS_LABELS: Record<number, string> = {
  0: 'Pending ingestion',
  1: 'Processing chunks',
  2: 'Indexed & ready',
  3: 'Failed',
};

@Component({
  selector: 'app-semantic-search',
  standalone: true,
  imports: [DecimalPipe],
  templateUrl: './semantic-search.component.html',
  styleUrl: './semantic-search.component.scss',
})
export class SemanticSearchComponent {
  private readonly api = inject(DocumentRagApiService);

  readonly query = signal('');
  readonly topK = signal(5);
  readonly results = signal<SearchResultChunk[]>([]);
  readonly searching = signal(false);
  readonly searched = signal(false);
  readonly error = signal<string | null>(null);

  onQueryInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.query.set(input.value);
  }

  onTopKInput(event: Event): void {
    const input = event.target as HTMLInputElement;
    const parsed = Number.parseInt(input.value, 10);
    this.topK.set(Number.isFinite(parsed) && parsed > 0 ? parsed : 5);
  }

  runSearch(event: Event): void {
    event.preventDefault();
    const trimmed = this.query().trim();
    if (!trimmed || this.searching()) {
      return;
    }

    this.searching.set(true);
    this.searched.set(true);
    this.error.set(null);

    this.api
      .search({ query: trimmed, topK: this.topK() })
      .pipe(finalize(() => this.searching.set(false)))
      .subscribe({
        next: (chunks) => {
          this.results.set(chunks);
        },
        error: (err) => {
          this.results.set([]);
          this.error.set(err?.error?.message ?? 'Search request failed.');
        },
      });
  }

  formatScoreValue(value?: number | null, digits = 4): string | null {
    return typeof value === 'number' && Number.isFinite(value) ? value.toFixed(digits) : null;
  }

  formatSimilarityPercent(score?: number | null): string | null {
    if (typeof score !== 'number' || !Number.isFinite(score)) {
      return null;
    }
    const pct = score <= 1 ? score * 100 : score;
    return `${pct.toFixed(1)}%`;
  }

  formatDocTitle(fileName?: string | null): string {
    if (!fileName) {
      return 'Untitled Document';
    }
    return fileName
      .replace(/\.[^/.]+$/, '')
      .replace(/[_-]+/g, ' ')
      .trim();
  }

  protected describeDistance(distance: number | null | undefined): string {
    if (distance === null || distance === undefined || Number.isNaN(distance)) {
      return 'Distance unavailable';
    }

    if (distance <= 0.25) {
      return `${distance.toFixed(4)} (High match)`;
    }

    if (distance <= 0.5) {
      return `${distance.toFixed(4)} (Moderate match)`;
    }

    return `${distance.toFixed(4)} (Low match)`;
  }

  protected getStatusLabel(status: DocumentStatusCode): string {
    if (typeof status === 'number') {
      return STATUS_LABELS[status] ?? `Status (${status})`;
    }

    if (typeof status === 'string' && status.trim().length > 0) {
      const numeric = Number(status);
      if (!Number.isNaN(numeric)) {
        return STATUS_LABELS[numeric] ?? `Status (${numeric})`;
      }
      return status;
    }

    return 'Unknown status';
  }
}
