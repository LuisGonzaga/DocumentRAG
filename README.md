# DocumentRAG

Enterprise-grade **Retrieval-Augmented Generation (RAG)** platform built with **.NET 11**, **Angular 22**, **PostgreSQL (`pgvector`)**, **RabbitMQ**, and **Ollama**.

Designed to ingest complex corporate documents (contracts, compliance manuals, technical specifications), extract structured knowledge, and deliver verifiable, citation-backed answers with strict data privacy controls.

---

## Architecture Overview

```mermaid
flowchart LR
    UI[Angular 22 UI] -->|Upload PDF / Query| API[.NET 11 API]
    API -->|Store File| FS[(Local / Cloud Storage)]
    API -->|Publish Event| MQ[RabbitMQ]
    MQ -->|Consume Job| WRK[.NET 11 Worker]
    WRK -->|Extract, Chunk & Embed| OLL[Ollama / Cloud LLM]
    WRK -->|Persist Vectors & Metadata| DB[(PostgreSQL + pgvector)]
    API -->|Hybrid Search| DB
    API -->|Stream Response + Citations| UI
```

## Key Architectural Highlights

* **Asynchronous Ingestion Pipeline:** Document uploads are decoupled from text extraction, OCR, chunking, and embedding generation via RabbitMQ, preventing API blocking on heavy files.
* **Hybrid Search (`pgvector` + Full-Text):** Combines semantic vector similarity with PostgreSQL native full-text search to ensure both conceptual understanding and exact keyword/clause matching.
* **Model-Agnostic AI Layer:** Built on Microsoft Semantic Kernel to seamlessly switch between local open-source models (Ollama for GDPR/data privacy compliance) and cloud providers (Azure OpenAI / OpenAI).
* **Storage Abstraction:** Decoupled file persistence (`IFileStorageService`) supporting local filesystem storage for lightweight local development and cloud object storage (Azure Blob / S3) for production deployments.

## Tech Stack

* **Backend:** .NET 11, C# 15, Entity Framework Core, Microsoft Semantic Kernel, MassTransit, SignalR
* **Database:** PostgreSQL 17 with `pgvector`
* **Messaging:** RabbitMQ 4.0
* **AI & Embeddings:** Ollama (`qwen3-vl`, `nomic-embed-text`)
* **Frontend:** Angular 22 (Signals, Standalone Components)
* **Infrastructure & Testing:** Docker Compose, Testcontainers, OpenTelemetry

## Getting Started (Local Infrastructure)

- **File storage (local dev):** Both `DocumentRAG.Api` and `DocumentRAG.Worker` use `LocalFileStorageService` with a shared `Storage:LocalPath` ("LocalPath": "C:\\Users\\[username]\\source\\repos\\DocumentRAG\\.data\\storage") on the local machine so uploaded files remain accessible to the background worker.

## Backend
[DocumentRAG.Back](https://github.com/LuisGonzaga/DocumentRAG/blob/main/src/Backend/README.md) The backend is built in C# on .NET 11 using Entity Framework Core with PostgreSQL for persistence and RabbitMQ to coordinate asynchronous document processing. Local Ollama models handle embeddings and response generation behind the API so document ingestion and retrieval run without external cloud dependencies.

## Frontend
[DocumentRAG.UI](https://github.com/LuisGonzaga/DocumentRAG/blob/main/src/Frontend/README.md) The frontend is a zoneless Angular application built with standalone components, Signals, FormsModule, HttpClient, and SCSS for a clean showcase interface. It uses a dual-tabbed Questions and Sources layout with a side-panel preview to display conversation turns, inspect documents, and upload files against the API.

### Prerequisites

* [Docker Desktop](https://www.docker.com/products/docker-desktop/)
* [.NET 11 SDK](https://dotnet.microsoft.com/)
* [Node.js 22+](https://nodejs.org/) & [Angular CLI 22](https://www.npmjs.com/package/@angular/cli)


## License

This project is licensed under the [Apache License 2.0](LICENSE).
