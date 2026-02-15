# ContractFlow

**AI-powered contract & document intelligence platform** — Upload contracts, extract key terms with AI, assess risk, and track approvals with a full audit trail. Built with **ASP.NET Core MVC**, **.NET 9**, and optional **OpenAI** integration.

A portfolio project demonstrating enterprise .NET, clean architecture, AI integration, and real business logic — suitable for senior/lead roles at companies like Microsoft, Google, and Adobe.

---

## Table of contents

- [Features](#features)
- [Project structure](#project-structure)
- [Architecture](#architecture)
- [Design patterns](#design-patterns)
- [Tech stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Getting started](#getting-started)
- [Configuration](#configuration)
- [Production deployment](#production-deployment)
- [Project highlights for interviews](#project-highlights-for-interviews)
- [Possible extensions](#possible-extensions)
- [License](#license)

---

## Features

| Feature | Description |
|--------|--------------|
| **Document upload** | Upload PDF or text (`.txt`, `.md`). Files stored in Azure Blob Storage or a local folder. |
| **Text extraction** | PDF text extraction via PdfPig; plain-text support for `.txt` and `.md`. |
| **AI contract analysis** | Optional OpenAI integration: summary, risk level (Low/Medium/High), parties, key dates, key clauses, red flags. |
| **Ask about this document** | RAG-style Q&A: on the document detail page, ask a question and get an answer based only on that document’s text (same OpenAI integration). |
| **Approval workflow** | Document lifecycle: **Draft** → **In Review** → **Approved** / **Rejected**. |
| **Audit log** | Immutable history: who uploaded, who approved, status changes — for compliance. |
| **Download** | Download the original file from blob storage. |

---

## Project structure

```
ContractFlow/
├── ContractFlow.slnx                    # Solution file
├── README.md
├── HOW-TO-RUN.md                        # Step-by-step run guide
├── .gitignore
│
└── src/
    ├── ContractFlow.Core/               # Domain layer (no external dependencies)
    │   ├── ContractFlow.Core.csproj
    │   ├── Entities/
    │   │   ├── Document.cs              # Document entity & versioning
    │   │   ├── DocumentStatus.cs        # Draft, InReview, Approved, Rejected, Archived
    │   │   ├── ApprovalStatus.cs        # Approval state enum
    │   │   └── AuditLogEntry.cs         # Audit trail record
    │   ├── Interfaces/
    │   │   ├── IDocumentRepository.cs   # Document persistence
    │   │   ├── IBlobStorageService.cs   # File storage (Azure or local)
    │   │   ├── IContractAnalysisService.cs  # AI analysis (OpenAI)
    │   │   ├── ITextExtractionService.cs    # PDF/text extraction
    │   │   └── IAuditLogRepository.cs   # Audit log persistence
    │   └── DTOs/
    │       └── DocumentViewModel.cs     # List & detail view models
    │
    ├── ContractFlow.Infrastructure/     # Data & external services
    │   ├── ContractFlow.Infrastructure.csproj
    │   ├── Data/
    │   │   ├── AppDbContext.cs          # EF Core DbContext
    │   │   ├── DocumentRepository.cs    # IDocumentRepository implementation
    │   │   └── AuditLogRepository.cs    # IAuditLogRepository implementation
    │   ├── Services/
    │   │   ├── BlobStorageService.cs    # Azure Blob or local folder
    │   │   ├── OpenAIContractAnalysisService.cs  # OpenAI API client
    │   │   └── TextExtractionService.cs # PdfPig + plain text
    │   ├── Migrations/
    │   │   ├── 20250208000000_Initial.cs
    │   │   └── AppDbContextModelSnapshot.cs
    │   └── DependencyInjection.cs       # Registers all Infrastructure services
    │
    └── ContractFlow.Web/                # ASP.NET Core MVC app
        ├── ContractFlow.Web.csproj
        ├── Program.cs                   # Entry point & app configuration
        ├── appsettings.json             # Connection strings, Blob, OpenAI
        ├── appsettings.Development.json
        ├── Controllers/
        │   ├── HomeController.cs        # Home & Privacy
        │   └── DocumentsController.cs   # Upload, list, detail, analyze, status, download
        ├── Models/
        │   └── ErrorViewModel.cs
        ├── Views/
        │   ├── Shared/                  # _Layout, _ViewImports, Error
        │   ├── Home/                    # Index, Privacy
        │   └── Documents/               # Index, Upload, Detail
        ├── Properties/
        │   └── launchSettings.json      # Ports (5000, 5001)
        └── wwwroot/                     # Static files (CSS, JS, favicon)
```

---

## Architecture

High-level flow: **User (browser)** → **MVC (Controllers/Views)** → **Services (via interfaces)** → **Persistence (DB + Blob)** and **AI (OpenAI)**.

```
┌─────────────────────────────────────────────────────────────────────────────┐
│                              ContractFlow.Web                                │
│  ┌─────────────┐    ┌──────────────────────┐    ┌─────────────────────┐   │
│  │   Browser   │───▶│  DocumentsController  │───▶│  HomeController     │   │
│  │   (Razor)   │    │  (Upload, List,       │    │  (Index, Privacy)   │   │
│  └─────────────┘    │   Detail, Analyze,   │    └─────────────────────┘   │
│                     │   AskQuestion)       │                                │
│                     └───────────┬──────────┘                                │
└─────────────────────────────────┼─────────────────────────────────────────┘
                                  │
                                  ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                         ContractFlow.Core (Interfaces)                        │
│  IDocumentRepository │ IBlobStorageService │ IContractAnalysisService        │
│  ITextExtractionService │ IAuditLogRepository                               │
└─────────────────────────────────┬───────────────────────────────────────────┘
                                  │
                                  ▼
┌─────────────────────────────────────────────────────────────────────────────┐
│                      ContractFlow.Infrastructure                             │
│  ┌──────────────────┐  ┌─────────────────────┐  ┌──────────────────────┐ │
│  │ DocumentRepository│  │ BlobStorageService   │  │ OpenAIContract        │ │
│  │ AuditLogRepository│  │ (Azure / local)      │  │ AnalysisService      │ │
│  └────────┬─────────┘  └──────────┬──────────┘  └──────────┬─────────────┘ │
│           │                      │                         │               │
│  ┌────────▼─────────┐  ┌────────▼──────────┐  ┌──────────▼─────────────┐ │
│  │ AppDbContext     │  │ File system /      │  │ OpenAI API             │ │
│  │ (EF Core)        │  │ Azure Blob Storage  │  │ (chat/completions)     │ │
│  └────────┬─────────┘  └───────────────────┘  └────────────────────────┘ │
│           │                                                                  │
│  ┌────────▼─────────┐  ┌─────────────────────┐                            │
│  │ SQLite /         │  │ TextExtractionService│                            │
│  │ SQL Server       │  │ (PdfPig, .txt/.md)   │                            │
│  └──────────────────┘  └─────────────────────┘                            │
└─────────────────────────────────────────────────────────────────────────────┘
```

**Data flow (e.g. Upload + Analyze):**

1. User uploads a file → `DocumentsController.Upload` receives it.
2. `ITextExtractionService` extracts text (PDF via PdfPig or plain text).
3. `IBlobStorageService` stores the file (Azure Blob or local `uploads/`).
4. `IDocumentRepository` saves document metadata (EF Core → SQLite/SQL Server).
5. `IAuditLogRepository` records "Uploaded" in the audit log.
6. On **Run AI analysis:** controller gets text from blob + extraction → `IContractAnalysisService.AnalyzeAsync` (OpenAI) → result saved back via `IDocumentRepository` and audit log updated.
7. On **Ask about this document:** user submits a question on the Detail page → `DocumentsController.AskQuestion` → `IContractAnalysisService.AnswerQuestionAsync` (OpenAI, document text as context) → answer shown on the same page; no persistence of Q&A (stateless).

---

## Design patterns

| Pattern | Where it's used |
|--------|-------------------|
| **Clean Architecture / Onion** | Core has no dependencies; Infrastructure and Web depend on Core. Domain and interfaces live in Core. |
| **Repository pattern** | `IDocumentRepository`, `IAuditLogRepository` abstract persistence; implementations in Infrastructure. |
| **Service layer** | Business operations (upload, analyze, status change) go through services, not raw DB in controllers. |
| **Dependency injection** | All services registered in `DependencyInjection.cs`; controllers receive interfaces via constructor. |
| **Options pattern** | `BlobStorageOptions`, `OpenAIOptions` bound from `appsettings.json` and injected as `IOptions<T>`. |
| **Single Responsibility** | Each class has one job: e.g. `BlobStorageService` only handles blob I/O; `OpenAIContractAnalysisService` only calls OpenAI. |

---

## Tech stack

| Layer | Technologies |
|-------|----------------|
| **Web** | ASP.NET Core MVC (.NET 9), Razor views, Bootstrap 5 |
| **Core** | .NET 9 class library — entities, DTOs, interfaces only |
| **Data** | Entity Framework Core 9 — SQLite (dev) / SQL Server (prod) |
| **Storage** | Azure.Storage.Blobs (optional) or local folder |
| **AI** | OpenAI API (gpt-4o-mini) via HttpClient; optional key |
| **PDF** | UglyToad.PdfPig for text extraction |

---

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- (Optional) [OpenAI API key](https://platform.openai.com/api-keys) for AI analysis
- (Optional) Azure Storage connection string for blob storage in production

---

## Getting started

### 1. Clone and restore

```bash
git clone https://github.com/riyanmohmmeed-dev/ContractFlow.git
cd ContractFlow
dotnet restore
```

### 2. Run the web app

```bash
dotnet run --project src/ContractFlow.Web
```

- **HTTPS:** https://localhost:5001  
- **HTTP:** http://localhost:5000  

The app creates the SQLite database and applies migrations on first run. Files are stored under `src/ContractFlow.Web/uploads/` when no Azure connection string is set.

### 3. Try it

1. Open **Upload Document** → choose a PDF or `.txt` file → Upload.
2. Open the document → click **Run AI analysis** (placeholder if no API key; real analysis with key).
3. Use **Documents** to list, download, or change status (Draft → In Review → Approve/Reject).
4. **Ask about this document:** On a document’s Detail page, type a question in “Ask about this document” (e.g. “What is the termination clause?”), click **Ask** — the page shows the question and answer below. Uses the same OpenAI config as contract analysis; if `OpenAI:ApiKey` is not set, you’ll see the “Configure OpenAI:ApiKey…” message.

For a step-by-step run guide, see [HOW-TO-RUN.md](HOW-TO-RUN.md).

---

## Configuration

### OpenAI (optional)

In `src/ContractFlow.Web/appsettings.Development.json` or User Secrets:

```json
{
  "OpenAI": {
    "ApiKey": "sk-your-openai-api-key",
    "Model": "gpt-4o-mini",
    "BaseUrl": "https://api.openai.com/v1/"
  }
}
```

Without `ApiKey`, "Run AI analysis" and "Ask about this document" return a short placeholder message asking you to set `OpenAI:ApiKey`.

### Azure Blob Storage (optional)

In `appsettings.json` or environment variables:

```json
"BlobStorage": {
  "ConnectionString": "DefaultEndpointsProtocol=https;AccountName=...;AccountKey=...",
  "ContainerName": "documents",
  "LocalFolder": "uploads"
}
```

Omit `ConnectionString` to use `LocalFolder` (local file storage).

### Database

- **Default:** SQLite — `Data Source=ContractFlow.db` (in the Web project directory).
- **SQL Server:** Set `ConnectionStrings:DefaultConnection` to your SQL Server connection string. For SQL Server you need a separate migration (see [Production deployment](#production-deployment)).

---

## Production deployment

- **Database:** Use SQL Server (or another provider). Add a new migration for SQL Server from the Web project:
  ```bash
  dotnet ef migrations add InitialSqlServer --project src/ContractFlow.Infrastructure --startup-project src/ContractFlow.Web --context AppDbContext
  ```
  Ensure the startup project is configured to use SQL Server when generating the migration.
- **Storage:** Prefer Azure Blob with a private container and connection string from Key Vault or environment variables.
- **Secrets:** Do not commit `OpenAI:ApiKey` or `BlobStorage:ConnectionString`; use Azure Key Vault, environment variables, or host-specific config.

---

## Project highlights for interviews

- **Clean separation of concerns:** Core (domain) → Infrastructure (data + AI + storage) → Web (UI only).
- **Testability:** All external concerns behind interfaces; easy to mock repositories and AI for unit tests.
- **Real business logic:** Document lifecycle, approval workflow, audit trail, risk levels.
- **AI integration:** Pluggable contract analysis (OpenAI); can extend to Azure OpenAI or other providers.
- **Cloud-ready:** Abstracted blob storage (Azure or local), EF Core with multiple providers.

---

## Possible extensions

- **Authentication:** ASP.NET Core Identity or Azure AD B2C for user and role-based approval.
- **Document versioning UI:** New version = new row with `ParentDocumentId`; add a diff view between versions.
- **RAG Q&A:** ✅ Implemented — "Ask about this document" on the Detail page (uses existing OpenAI; no embeddings). Possible next step: add embeddings + vector store for larger docs.
- **MCP server:** Expose document metadata or summaries via Model Context Protocol for Copilot/Cursor.

---

## License

MIT.
