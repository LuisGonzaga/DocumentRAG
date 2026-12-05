import { Component, inject, output, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { DocumentRagApiService } from '../../services/document-rag-api.service';

@Component({
  selector: 'app-document-upload',
  standalone: true,
  templateUrl: './document-upload.component.html',
  styleUrl: './document-upload.component.scss',
})
export class DocumentUploadComponent {
  private readonly api = inject(DocumentRagApiService);

  readonly uploaded = output<void>();
  readonly selectedFile = signal<File | null>(null);
  readonly uploading = signal(false);
  readonly message = signal<string | null>(null);
  readonly error = signal<string | null>(null);

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0] ?? null;
    this.selectedFile.set(file);
    this.message.set(null);
    this.error.set(null);
  }

  upload(): void {
    const file = this.selectedFile();
    if (!file || this.uploading()) {
      return;
    }

    this.uploading.set(true);
    this.error.set(null);
    this.message.set(null);

    this.api
      .uploadDocument(file)
      .pipe(finalize(() => this.uploading.set(false)))
      .subscribe({
        next: () => {
          this.message.set(`Uploaded "${file.name}". Worker ingestion queued.`);
          this.selectedFile.set(null);
          this.uploaded.emit();
        },
        error: (err) => {
          this.error.set(err?.error?.message ?? `Failed to upload "${file.name}".`);
        },
      });
  }
}