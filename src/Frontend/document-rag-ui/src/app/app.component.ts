import { Component, viewChild } from '@angular/core';
import { DocumentUploadComponent } from './components/document-upload/document-upload.component';
import { DocumentListComponent } from './components/document-list/document-list.component';
import { SemanticSearchComponent } from './components/semantic-search/semantic-search.component';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    DocumentUploadComponent,
    DocumentListComponent,
    SemanticSearchComponent,
  ],
  templateUrl: './app.component.html',
  styleUrl: './app.component.scss',
})
export class AppComponent {
  private readonly documentList = viewChild(DocumentListComponent);

  onDocumentUploaded(): void {
    this.documentList()?.refresh();
  }
}