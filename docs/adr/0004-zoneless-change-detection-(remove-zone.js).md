
# ADR 0004: Use Zoneless Change Detection (Remove `zone.js`)

## Status

Accepted

## Context

When starting the Angular development server (`npx ng serve`), Vite failed with a pre-transform resolution error:

Failed to resolve import "zone.js" from ".angular/vite-root/document-rag-ui/polyfills.js"



The project was scaffolded without `zone.js` in `package.json`, while `angular.json` still listed `"zone.js"` under `polyfills`. In addition, all UI components (`DocumentUploadComponent`, `DocumentListComponent`, and `SemanticSearchComponent`) are standalone components built with Angular signals (`signal`, `viewChild`).


## Decision

Remove `zone.js` completely and use Angular's built-in zoneless change detection:

* Register `provideZonelessChangeDetection()` in `src/app/app.config.ts`.
* Keep `"polyfills": []` across `build` and `test` targets in `angular.json`.
* Do not add `zone.js` to `package.json` or manually edit `package-lock.json`.

## Consequences

* **Positive:** Eliminates the Vite polyfill resolution crash, reduces initial bundle size, and aligns change detection directly with Angular signals.
* **Trade-off:** Async state updates that occur outside Angular signals or event bindings must update signals explicitly so the UI stays in sync.
* **Maintenance:** Any future changes to `angular.json` must keep `"polyfills": []` and clear `.angular` if Vite caches old polyfill entries.
