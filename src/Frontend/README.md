
# DocumentRAG UI

Angular frontend for **DocumentRAG**. It provides document upload, document management, and semantic search connected to the DocumentRAG backend API.

## Tech Stack

- Angular with standalone components and signals
- Zoneless change detection (`provideZonelessChangeDetection()`)
- HTTP client (`provideHttpClient()`)
- SCSS styling
- TypeScript `~6.0.0`

## Project Structure

```text
src/
├── app/
│   ├── components/
│   │   ├── document-upload/
│   │   ├── document-list/
│   │   └── semantic-search/
│   ├── environments/
│   │   ├── environment.ts
│   │   └── environment.development.ts
│   ├── models/
│   │   └── document-rag.models.ts
│   ├── services/
│   │   └── document-rag-api.service.ts
│   ├── app.ts
│   ├── app.html
│   ├── app.scss
│   ├── app.config.ts
│   └── app.routes.ts
└── styles.scss
```

## Data Models & UI Behavior
Document Status Mapping (DocumentListComponent): Maps numeric or string backend status values (0 = Uploaded, 1 = Extracting, 2 = Chunking, 3 = Embedding, 4 = Indexed, 5 = Failed) to readable labels via getStatusLabel(...), with status typed on DocumentItem in src/app/models/document-rag.models.ts.

Semantic Search Results (SemanticSearchComponent): Uses SearchResultChunk fields (chunkId, documentId, fileName, pageNumber, chunkIndex, content, cosineDistance, similarityScore) and formats cosineDistance into a match description in the UI.

## Configuration
Set the backend API URL in src/app/environments/environment.ts and src/app/environments/environment.development.ts:

```text
TypeScript
export const environment = {
  production: false,
  apiBaseUrl: 'http://localhost:5217',
};
```

In angular.json, keep polyfills set to [] for zoneless mode and point fileReplacements to src/app/environments/....

## Setup
Start the DocumentRAG backend API on http://localhost:5217, then install frontend packages from src/Frontend/document-rag-ui:


PowerShell
```text
npm install
```

## Commands
Start the dev server at http://localhost:4200:


PowerShell
```text
npx ng serve
```

Build for production:


PowerShell
```text
npx ng build
```

Run tests:


PowerShell
```text
npx ng test
```

## Troubleshooting
Compiler Error on startup: Keep typescript at ~6.0.0. TypeScript 7.x is not compatible with the Angular compiler.

Stale zone.js or Vite cache: Delete .angular and run npx ng serve again:

PowerShell
```text
Remove-Item -Recurse -Force .\.angular -ErrorAction SilentlyContinue
npx ng serve
```

