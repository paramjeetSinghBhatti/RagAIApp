# RagAIApp

A sample **ASP.NET Core RAG (Retrieval-Augmented Generation) application** built with .NET, PostgreSQL + pgvector, and Ollama.

This project demonstrates how to combine **semantic search (embeddings + vector database)** with a **local LLM** to answer questions using your own data.

---

## 🚀 Features

- ASP.NET Core Minimal API
- PostgreSQL with **pgvector** for semantic search
- Local embeddings using **nomic-embed-text**
- Local LLM using **Ollama (phi3:mini)**
- Retrieval-Augmented Generation (RAG) pipeline
- OpenAI-compatible client abstraction (works with Ollama)

---

## 🧠 What This App Demonstrates

This project focuses on **Step 1 and Step 2 of RAG**:

### ✅ Step 1 – Embeddings & Vector Storage
- Convert documents into embeddings
- Store vectors in PostgreSQL using pgvector
- Persist and query embeddings efficiently

### ✅ Step 2 – Retrieval + Generation
- Embed user questions
- Perform similarity search using vector distance
- Inject retrieved context into an LLM prompt
- Generate answers grounded in retrieved data

---

## 🏗 Architecture Overview

User Question
↓
Embedding Model (nomic-embed-text)
↓
Vector Search (pgvector)
↓
Relevant Context
↓
LLM (phi3:mini via Ollama)
↓
Final Answer


---

## 📦 Requirements

- .NET 9 SDK
- PostgreSQL with `pgvector` extension
- Ollama installed locally
- Docker (recommended for PostgreSQL)

---

## 🐘 Database Setup (PostgreSQL + pgvector)

Create the documents table:

```sql
CREATE EXTENSION IF NOT EXISTS vector;

CREATE TABLE documents (
    id SERIAL PRIMARY KEY,
    content TEXT NOT NULL,
    embedding VECTOR(768) NOT NULL
);
---

## appsettigs.json

{
  "ConnectionStrings": {
    "PgVectorDb": "Host=localhost;Port=5432;Database=ragdb;Username=postgres;Password=postgres"
  },
  "OpenAI": {
    "BaseUrl": "http://localhost:11434/v1",
    "ApiKey": "ollama",
    "Model": "phi3:mini",
    "EmbeddingModel": "nomic-embed-text"
  }
}

