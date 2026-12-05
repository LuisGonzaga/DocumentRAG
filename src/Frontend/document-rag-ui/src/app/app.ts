import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { DocumentUploadComponent } from './components/document-upload/document-upload.component';
import { DocumentListComponent } from './components/document-list/document-list.component';
import { SemanticSearchComponent } from './components/semantic-search/semantic-search.component';

@Component({
  imports: [
    RouterOutlet,
    DocumentUploadComponent,
    DocumentListComponent,
    SemanticSearchComponent,
  ],
  selector: 'app-root',
  styleUrl: './app.scss',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('DocumentRAG');
}