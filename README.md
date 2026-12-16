# YMH219 Chatbot — LLM Desktop Application

A C#/.NET Windows Forms chatbot for the Object-Oriented Programming (Nesne Tabanlı Programlama) course. It communicates with a real local Ollama language model over asynchronous HTTP/JSON, remembers the ordered conversation across turns, and provides recoverable error handling.

**University:** Fırat University  
**Course:** YMH 219 — Nesne Tabanlı Programlama  
**Assignment:** LLM ile Sohbet Botu (Chatbot)  
**Author:** ALAA K M MADI  
**Deadline:** 20 December 2026

[![Windows .NET CI](https://github.com/alaamadii/YMH219-Chatbot/actions/workflows/dotnet.yml/badge.svg?branch=main)](https://github.com/alaamadii/YMH219-Chatbot/actions/workflows/dotnet.yml)

## Features
- Send messages and display role-labeled assistant replies from the configured Ollama model.
- Maintain full ordered context across successful turns; cancel, clear and retry without losing a failed draft.
- Asynchronous non-streaming HTTP POST to `/api/chat`, typed JSON contracts and recoverable network/model/response errors.
- Select an installed model and optionally set a custom system instruction.
- Explicitly save, load or delete a single local chat archive; no automatic persistence.
- Resizable native desktop interface, multiline input and selectable transcript.

## Current status
**Final verification:** Windows .NET 10 build and 148 automated tests passed locally. A real local Ollama conversation, context follow-up and offline recovery were observed; see [testing evidence](docs/TESTING.md). The strict warnings-as-errors build is blocked locally by NuGet advisory service access (NU1900).

## Screenshots

Genuine captures from the running Windows application with local `qwen2.5:1.5b`:

![Actual conversation and context follow-up](docs/screenshots/conversation-context.png)

![Offline error with preserved history and draft](docs/screenshots/offline-error.png)

## Technology
| Component | Technology |
|---|---|
| Language and platform | C#, .NET 10, Windows Forms (`net10.0-windows`) |
| Local LLM | Ollama, default downloaded model `qwen2.5:1.5b` |
| HTTP / JSON | HttpClient, System.Net.Http.Json, System.Text.Json |
| Storage | In-memory ordered collection; optional versioned JSON in LocalAppData |
| Tests | xUnit 2.9.3, xUnit runner 3.1.4, Microsoft.NET.Test.Sdk 17.14.1 |
| CI | GitHub Actions, Windows runner, warning-free Release build |

## Setup and run (Windows)

### 1. Prepare the development environment
Install a stable [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0), Git and [Ollama for Windows](https://ollama.com/download/windows). VS Code with C# tooling or compatible Visual Studio with the .NET desktop development workload may be used; CLI commands below do not require opening Visual Studio.

```powershell
git clone https://github.com/alaamadii/YMH219-Chatbot.git
cd YMH219-Chatbot
dotnet --info
dotnet restore Chatbot.slnx
dotnet build Chatbot.slnx --configuration Release --no-restore -warnaserror
dotnet test Chatbot.slnx --configuration Release --no-build
```

### 2. Configure the local model
Follow [Ollama configuration](docs/LLM_CONFIGURATION.md) to disable Ollama cloud features and restart the server. Confirm the setting is active, then use:

```powershell
ollama --version
ollama pull qwen2.5:1.5b
ollama list
Invoke-RestMethod -Uri http://localhost:11434/api/tags
```

The initial model download requires internet. The app uses localhost:11434 and does not automatically start Ollama or download models.

### 3. Launch the application
```powershell
dotnet run --project src/Chatbot.App --configuration Release
```

Type a study question and press Send (Enter); Shift+Enter inserts a new line. Ask a follow-up to demonstrate context. Stop Ollama normally and test error recovery, then restart and retry. See the [user guide](docs/USER_GUIDE.md).

Optional real C# connectivity and context diagnostic, **only after confirming local-only Ollama**:
```powershell
dotnet run --project tools/Chatbot.LiveCheck --configuration Release -- --confirm-local
```
The diagnostic sends two fixed synthetic prompts and does not test WinForms rendering.

## Architecture

```mermaid
flowchart LR
  Form["MainForm / WinForms"] --> Session["ChatSession"]
  Session --> Manager["ConversationManager"]
  Manager --> Contract["IChatService"]
  Adapter["OllamaChatService"] -. implements .-> Contract
  Adapter --> API["Ollama localhost:11434"]
  Session --> Catalog["IModelCatalog"]
  Session --> Store["IConversationStore"]
```

| Project | Responsibility |
|---|---|
| `src/Chatbot.App` | WinForms, session presentation state and application composition |
| `src/Chatbot.Core` | Immutable message models, service contracts, context and typed results |
| `src/Chatbot.Infrastructure` | Ollama HTTP/JSON, model catalog and optional local archive |
| `tests/Chatbot.*.Tests` | Core, provider and presentation-state regression tests |
| `tools/Chatbot.LiveCheck` | Opt-in real adapter/context diagnostic |
| `docs/` | Requirements, architecture, testing, user guidance and submission evidence |

A request sends the full prior successful message sequence and the new user message. Only a validated successful assistant reply commits the pair. Errors and cancellations do not invent answers or append incomplete turns. The provider is encapsulated behind an interface and the UI never constructs HTTP payloads.

## Verified automated quality

| Test project | Passed |
|---|---:|
| Core | 46 |
| Infrastructure | 81 |
| App presentation | 21 |
| **Total** | **148** |

[Phase 07 PR Windows CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49744345343) and [merged main Windows CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49745023956) succeeded with .NET SDK 10.0.405, **0 warnings, 0 errors, 0 failed or skipped tests**. These tests use synthetic HTTP/provider fixtures and are not live Ollama or visual UI evidence.

## Limitations and privacy

The local strict build reports NU1900 when NuGet's advisory endpoint is unavailable; the repository Windows CI passed without warnings.

- Actual Windows GUI, local downloaded-model responses, context follow-up and offline retry were verified on 16 December 2026; see the testing record. Other manual cases remain open.
- Model responses can be inaccurate; response speed and context capacity depend on the machine and selected model.
- Complete JSON responses are bounded to 4 MiB for chat, 1 MiB for tags, and 64 KiB for inspected 404 errors. Oversized responses are rejected, not truncated.
- The transport accepts loopback origins only. A localhost address alone does not prove offline inference; disable server cloud features.
- An explicitly saved archive at `%LocalAppData%/YMH219-Chatbot/conversation.json` is plaintext and excludes pending drafts. Clear does not delete the saved copy.
- No streaming, cloud fallback, automatic model pull, or auto-save/load. Use non-sensitive educational prompts.

## Documentation

| Topic | Document |
|---|---|
| Project scope and professor requirements | [Overview](docs/PROJECT_OVERVIEW.md), [Requirements](docs/REQUIREMENTS.md) |
| Object-oriented structure and data | [Architecture](docs/ARCHITECTURE.md), [Data model](docs/DATA_MODEL.md), [Context management](docs/CONTEXT_MANAGEMENT.md) |
| Provider and configurations | [API integration](docs/API_INTEGRATION.md), [Ollama configuration](docs/LLM_CONFIGURATION.md), [Technical stack](docs/TECH_STACK.md) |
| Interface and usage | [User guide](docs/USER_GUIDE.md), [UI design](docs/UI_DESIGN.md), [Troubleshooting](docs/TROUBLESHOOTING.md) |
| Errors, storage and privacy | [Error handling](docs/ERROR_HANDLING.md), [Conversation storage](docs/CONVERSATION_STORAGE.md), [Security and privacy](docs/SECURITY_PRIVACY.md) |
| Design and implementation history | [Decisions](docs/DECISIONS.md), [Development](docs/DEVELOPMENT.md), [Roadmap](docs/ROADMAP.md) |
| Quality and verification | [Testing](docs/TESTING.md), [Quality report](docs/QUALITY_REPORT.md), [Manual acceptance](docs/MANUAL_ACCEPTANCE.md) |
| Submission | [Submission report](docs/FINAL_SUBMISSION.md), [Checklist](docs/SUBMISSION_CHECKLIST.md), [Screenshot instructions](docs/screenshots/README.md), [Oral exam guide](docs/ORAL_EXAM_GUIDE.md) |

Developed by **ALAA K M MADI** for educational and lawful use.
