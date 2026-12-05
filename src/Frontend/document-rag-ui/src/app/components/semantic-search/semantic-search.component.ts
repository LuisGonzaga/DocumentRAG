import { Component, inject, signal } from '@angular/core';
import { DecimalPipe } from '@angular/common';
import { finalize } from 'rxjs';
import { SearchResultChunk } from '../../models/document-rag.models';
import { DocumentRagApiService } from '../../services/document-rag-api.service';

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
}