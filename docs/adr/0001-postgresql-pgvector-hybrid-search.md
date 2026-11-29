# ADR 0001: PostgreSQL with `pgvector` for Hybrid Search and Unified Persistence

* **Status:** Accepted
* **Date:** 2026-11-29
* **Deciders:** Luis Gonzaga

## Context
A production-grade Retrieval-Augmented Generation (RAG) system requires storing both structured relational metadata (documents, ingestion statuses, audit trails, page numbers) and high-dimensional vector embeddings for semantic retrieval. Additionally, corporate documents such as contracts and technical manuals frequently contain exact identifiers, clause numbers, and domain-specific terminology where pure vector similarity can underperform.

We evaluated three primary database strategies:
1. **Dedicated Vector Database (e.g., Qdrant, Pinecone) + Relational DB (SQL Server / MySQL):** High operational overhead, distributed transaction complexity, and data synchronization risks between two storage engines.
2. **SQL Server / MySQL alone:** Lack native, mature, open-source vector indexing and hybrid ranking capabilities comparable to specialized vector engines.
3. **PostgreSQL 17 with `pgvector`:** Single-engine persistence combining ACID relational guarantees, native Full-Text Search (`tsvector`), and vector similarity search (`HNSW` / `IVFFlat` indexes).

## Decision
We will use **PostgreSQL 17 with the `pgvector` extension** as the single source of truth for both relational data and vector embeddings, implementing **Hybrid Search** (combining cosine similarity over embeddings with PostgreSQL native Full-Text Search via Reciprocal Rank Fusion).

## Consequences
* **Positive:**
  * Eliminates dual-write consistency issues between relational metadata and vector stores.
  * Simplifies local development and CI/CD integration testing (single Docker container / Testcontainer).
  * Enables rich SQL filtering (e.g., restricting vector search by document ID, upload date, or tenant) within the same query execution plan.
* **Negative:**
  * At extreme scale (hundreds of millions of vectors), dedicated vector databases offer more specialized horizontal sharding, though PostgreSQL with HNSW indexing easily covers enterprise document workloads.