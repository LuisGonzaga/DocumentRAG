```markdown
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
│   ├── services/
│   │   └── document-rag-api.service.ts
│   ├── app.ts
│   ├── app.html
│   ├── app.scss
│   ├── app.config.ts
│   └── app.routes.ts
└── styles.scss

```

## Configuration

Set the backend API URL in `src/app/environments/environment.ts` and `src/app/environments/environment.development.ts`:

```ts
export const environment = {
  production: false,
  apiBaseUrl: 'http://localhost:5217',
};

```

In `angular.json`, keep `polyfills` set to `[]` for zoneless mode and point `fileReplacements` to `src/app/environments/...`.

## Setup

Start the DocumentRAG backend API on `http://localhost:5217`, then install frontend packages from `src/Frontend/document-rag-ui`:

```powershell
npm install

```

## Commands

Start the dev server at `http://localhost:4200`:

```powershell
npx ng serve

```

Build for production:

```powershell
npx ng build

```

Run tests:

```powershell
npx ng test

```

## Troubleshooting

* **Compiler `Error` on startup:** Keep `typescript` at `~6.0.0`. TypeScript 7.x is not compatible with the Angular compiler.
* **Stale `zone.js` or Vite cache:** Delete `.angular` and run `npx ng serve` again:

```powershell
Remove-Item -Recurse -Force .\.angular -ErrorAction SilentlyContinue
npx ng serve

```
