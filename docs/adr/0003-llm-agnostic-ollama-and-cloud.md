# ADR 0003: Model-Agnostic AI Orchestration Supporting Local (Ollama) and Cloud Providers

* **Status:** Accepted
* **Date:** 2026-11-29
* **Deciders:** Luis Gonzaga

## Context
Enterprise adoption of Generative AI faces two competing constraints:
* **Data Privacy & Compliance (GDPR):** Sensitive legal contracts, financial records, and internal policies often cannot leave corporate infrastructure or be sent to third-party external APIs.
* **Performance & Scalability:** Certain workloads or production environments benefit from managed cloud endpoints (such as Azure OpenAI) when higher throughput or larger frontier models are required.

Hardcoding a single vendor SDK directly into application services creates vendor lock-in and prevents running the system offline or in privacy-first environments.

## Decision
We will use **Microsoft Semantic Kernel** as our AI orchestration layer, configured via the Strategy/Options pattern to dynamically switch between:
* **Local Execution (`Ollama`):** Using `nomic-embed-text` for vector embeddings and `qwen3-vl` for multimodal OCR/text reasoning completely on-premises / locally.
* **Cloud Execution (`Azure OpenAI` / `OpenAI`):** Configurable via `appsettings.json` / environment variables without modifying application use cases.

## Consequences
* **Positive:**
  * Full GDPR and data-sovereignty compliance out of the box when running with Ollama.
  * Zero API token costs during development, automated testing, and local demos.
  * Seamless upgrade path to managed enterprise cloud endpoints via configuration changes.
* **Negative:**
  * Local inference latency depends on host hardware (CPU vs. GPU), requiring asynchronous ingestion queues and streaming responses (`SignalR`) to maintain a responsive user experience.
  * Embedding dimensions must remain consistent per index configuration if switching embedding providers.