# 🚀 AI-Powered RAG Backend (.NET + Gemini + Semantic Kernel)

## 🧠 Overview

This project is a **production-style Retrieval-Augmented Generation (RAG) system** built using modern AI engineering practices. It demonstrates how to build an **enterprise-ready AI backend** with document ingestion, vector search, and LLM orchestration.

---

## 🧠 Key Features

- 📄 **Document Ingestion**
  - Upload PDF / text files
  - Automatic parsing and processing

- ✂️ **Chunking Engine**
  - Intelligent text chunking with overlap
  - Optimized for semantic retrieval

- 🔍 **Embedding Generation**
  - Uses Gemini Embedding 001 for high-quality vector embeddings

- 🧠 **Vector Search (In-Memory)**
  - Custom cosine similarity implementation
  - Top-K semantic retrieval

- 🤖 **LLM Integration**
  - Uses Gemini 2.5 Flash for fast response generation
  - Abstracted via interface for multi-model support

- 🔄 **RAG Pipeline**
  - Query → Embedding → Retrieval → Context → LLM response

- ⚙️ **Semantic Kernel Integration**
  - Prompt orchestration
  - Extensible for plugins and tools

- ⚡ **Caching Layer**
  - In-memory caching for embeddings and responses
  - Improves performance and reduces API calls

- 🔀 **Multi-Model Architecture**
  - Pluggable LLM interface (`ILlmService`)
  - Easily extend to OpenAI, Claude, etc.

---

## 🏗️ Architecture
User Query
↓
Embedding Service (Gemini)
↓
Vector Search (Cosine Similarity)
↓
Top-K Relevant Chunks
↓
Prompt Builder (Semantic Kernel)
↓
LLM (Gemini Flash)
↓
Response

## 📁 Project Structure

Controllers/
ChatController.cs
DocumentController.cs

Services/
Interfaces/
ChunkingService.cs
GeminiEmbeddingService.cs
GeminiLlmService.cs
InMemoryVectorStore.cs
RagService.cs
PdfParser.cs
CacheService.cs

Models/
Helpers/
Prompts/

## 🔌 API Endpoints

### 📄 Upload Document


- Supports PDF and text files  
- Automatically processes and stores embeddings  

---

### 💬 Chat Query

{
  "query": "What services does the company provide?"
}

## Tech Stack
- .NET 8 Web API
- C#
- Google Gemini API
- Semantic Kernel
- PdfPig (PDF parsing)
- In-memory vector database

##⚡ How It Works
- Upload a document (PDF/Text)
- System extracts text and splits into chunks
- Each chunk is converted into embeddings
- Embeddings stored in vector database
- User query is embedded and matched
- Top relevant chunks are sent to LLM
- LLM generates contextual response

## Why This Project Stands Out
- Clean layered architecture
- Real-world RAG implementation
- No external vector DB dependency (POC-friendly)
- Extensible to enterprise-scale systems
- Demonstrates AI engineering + backend skills

## Future Enhancements
- Persistent vector DB (Qdrant / Pinecone)
- Hybrid search (keyword + vector)
- Streaming responses
- Authentication & rate limiting
- Frontend UI (React / Blazor)
- Docker deployment

## Use Cases
- Enterprise knowledge base chatbot
- Customer support automation
- Internal documentation assistant
- AI-powered search engine

## 👨‍💻 Author

Ravi Kant Dubey