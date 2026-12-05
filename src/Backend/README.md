# DocumentRAG Backend

The backend for **DocumentRAG** is a `.NET` solution providing document upload, asynchronous ingestion via RabbitMQ/MassTransit, local file storage, text chunking, vector embeddings via Ollama (`nomic-embed-text`), and semantic similarity search over PostgreSQL with `pgvector`.

## Architecture & Projects

The backend lives under `src\Backend` alongside xUnit test projects under `tests`:

* **`DocumentRAG.Domain`:** Core domain entities (`Document`, `DocumentChunk`) and lifecycle status (`DocumentStatus`).


* **`DocumentRAG.Application`:** Application contracts, events (`DocumentUploadedEvent`), and service interfaces (`IFileStorageService`, `ITextChunker`, `IEmbeddingGenerator`, `IDocumentTextExtractor`).


* **`DocumentRAG.Infrastructure`:** EF Core `DocumentRagDbContext` with PostgreSQL `pgvector` (768-dimensional embeddings and cosine distance `<=>`), `LocalFileStorageService`, `SlidingWindowTextChunker`, `OllamaEmbeddingGenerator`, `DeterministicEmbeddingGenerator`, and `AddInfrastructure` service registration.


* **`DocumentRAG.Api`:** HTTP API exposing document listing/upload (`GET /api/documents`, `POST /api/documents`) and semantic search (`POST /api/search`), publishing `DocumentUploadedEvent` on upload.


* **`DocumentRAG.Worker`:** Background worker consuming `DocumentUploadedEvent` from RabbitMQ to extract text, chunk content, generate embeddings, and index chunks.


* **`tests\DocumentRAG.UnitTests`:** xUnit unit tests for chunking, embedding generation, and domain entities.
* **`tests\DocumentRAG.IntegrationTests`:** xUnit integration tests using `WebApplicationFactory<Program>` (`IntegrationTestFactory`, `ApiEndpointsTests`) against PostgreSQL, RabbitMQ, and Ollama.

## Prerequisites

* **.NET SDK** (matching the solution target framework, e.g., `net11.0`).
* **PostgreSQL** on `localhost:5432` with the `pgvector` extension enabled and database `documentrag_db` (`Username=documentrag`).
* **RabbitMQ** running on `localhost` (`/` virtual host, default `guest` credentials).


* **Ollama** running on `http://localhost:11434` with the `nomic-embed-text` model (768 dimensions) pulled.


* **Local storage folder** (for example `C:\Users\Luis Gonzaga\source\repos\DocumentRAG\.data\storage`) shared across API and Worker.



## Configuration

Configure connection strings and service settings in `appsettings.Development.json` (or environment variables / user secrets):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=documentrag_db;Username=documentrag;Password=documentrag_dev_pwd"
  },
  "RabbitMq": {
    "Host": "localhost",
    "VirtualHost": "/",
    "Username": "guest",
    "Password": "guest"
  },
  "Storage": {
    "LocalPath": "C:\\Users\\Luis Gonzaga\\source\\repos\\DocumentRAG\\.data\\storage"
  },
  "Embeddings": {
    "Provider": "Ollama",
    "BaseUrl": "http://localhost:11434",
    "Model": "nomic-embed-text",
    "Dimensions": 768,
    "TimeoutSeconds": 60
  }
}

```

## Running the Backend

**Start Docker**

![Docker Up](images/docker-up.png)


Run commands from the repository root (`C:\Users\Luis Gonzaga\source\repos\DocumentRAG`):

1. **Apply EF Core migrations:**
```powershell
dotnet ef database update `
  --project .\src\Backend\DocumentRAG.Infrastructure\DocumentRAG.Infrastructure.csproj `
  --startup-project .\src\Backend\DocumentRAG.Api\DocumentRAG.Api.csproj

```


2. **Start the API:**
```powershell
dotnet run --project .\src\Backend\DocumentRAG.Api\DocumentRAG.Api.csproj

```
![Start the API](images/api.png)


3. **Start the Worker (in a separate terminal):**
```powershell
dotnet run --project .\src\Backend\DocumentRAG.Worker\DocumentRAG.Worker.csproj

```
![Start the Worker](images/worker.png)


## Testing

Stop any running `DocumentRAG.Api` process before running tests so MSBuild does not hit DLL file locks:

```powershell
# Unit tests
dotnet test .\tests\DocumentRAG.UnitTests\DocumentRAG.UnitTests.csproj

# Integration tests (requires PostgreSQL, RabbitMQ, and Ollama running)
dotnet test .\tests\DocumentRAG.IntegrationTests\DocumentRAG.IntegrationTests.csproj

```

## API Endpoints

* **`GET /api/documents`:** Lists uploaded documents and their chunk counts.
* **`POST /api/documents`:** Accepts a multipart file upload, saves it via `LocalFileStorageService`, creates a `Document` record, and publishes `DocumentUploadedEvent`.


* **`POST /api/search`:** Accepts a search query (`query`, `topK`), embeds the query, and returns matching `document_chunks` ordered by cosine distance (`<=>`).