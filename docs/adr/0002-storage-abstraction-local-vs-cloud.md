# ADR 0002: Storage Abstraction (`IFileStorageService`) for Local and Cloud Portability

* **Status:** Accepted
* **Date:** 2026-11-29
* **Deciders:** Luis Gonzaga

## Context
The ingestion pipeline must store raw uploaded documents (PDFs, scanned images) reliably so that:
1. The asynchronous background worker can retrieve and process files independently of the API request lifecycle.
2. The frontend split-screen viewer can stream the original document to display clickable page citations.

Initially, running a self-hosted S3-compatible object store (MinIO) inside Docker Compose was considered, but external container registry restrictions and extra memory overhead made local onboarding heavier and less reliable.

## Decision
We will abstract all binary file operations behind a domain-level interface (`IFileStorageService` in `DocumentRAG.Application`) with pluggable implementations in `DocumentRAG.Infrastructure`:
* **`LocalFileStorageService` (Default for Local Development):** Stores files in a structured, git-ignored local directory (`./storage`) with deterministic path partitioning.
* **`AzureBlobStorageService` / `S3StorageService` (Production):** Drop-in cloud object storage adapters configurable via dependency injection and environment settings.

## Consequences
* **Positive:**
  * Zero external object-storage container dependencies required to run the stack locally.
  * Faster startup times and lower RAM footprint on developer machines.
  * Clean separation of concerns: business logic and workers remain completely unaware of underlying storage infrastructure.
* **Negative:**
  * When running multiple API/Worker replicas in production, a shared cloud storage provider (Azure Blob or S3) or shared network volume must be configured instead of local container disk.