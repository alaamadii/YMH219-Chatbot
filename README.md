# YMH219 Chatbot — LLM Desktop Application

**Course:** Nesne Tabanlı Programlama (YMH 219)  
**Assignment:** Chatbot with LLMs  
**Submission deadline:** 20 December 2026  
**Repository:** https://github.com/alaamadii/YMH219-Chatbot

## Current status
**Phase 04: Ollama HTTP integration.** Core conversation management and its Windows CI passed in PR #3. The Infrastructure layer now implements actual asynchronous Ollama HTTP POST and JSON mapping, timeout/cancellation and typed errors. The desktop window remains informational until Phase 05 wires the adapter and transcript. The provider implementation has not been tested against a live model yet.

## Technology
- C# / .NET 10; Windows Forms desktop application.
- Independent Core (`net10.0`) and Infrastructure (`net10.0`) projects.
- xUnit 2.9.3, xunit.runner.visualstudio 3.1.4 and Microsoft.NET.Test.Sdk 17.14.1 (Phase 02 Windows restore/build/tests passed).
- Windows GitHub Actions build-and-test CI.
- Ollama local provider adapter with `HttpClient` and `System.Text.Json` (local installation and live verification separate).

## Project structure
```text
Chatbot.slnx
src/
  Chatbot.App/
  Chatbot.Core/
  Chatbot.Infrastructure/
tests/
  Chatbot.Core.Tests/
  Chatbot.Infrastructure.Tests/
docs/
.github/workflows/dotnet.yml
```

## Setup and run — Windows
Install a stable **.NET 10 SDK** and a Windows Forms-capable Visual Studio environment. Phase 02 and Phase 03 Windows CI verified restore, build and tests; Phase 04 CI and manual launch are separate:
```powershell
git clone https://github.com/alaamadii/YMH219-Chatbot.git
cd YMH219-Chatbot
dotnet --info
dotnet restore Chatbot.slnx
dotnet build Chatbot.slnx --configuration Release
dotnet test Chatbot.slnx --configuration Release
dotnet run --project src/Chatbot.App
```
The current shell is informational. Before the live demo, install [Ollama for Windows](https://ollama.com/download/windows), disable cloud features and pull the model:
```powershell
ollama --version
ollama pull qwen2.5:1.5b
ollama list
```
See [LLM configuration and manual smoke test](docs/LLM_CONFIGURATION.md) for local-only setup and real API verification.

## Implemented Core functions
- Immutable user/assistant/system messages and typed success/error results.
- A conversation manager that sends a read-only snapshot of all prior successful turns plus the pending message to an injected `IChatService`.
- Input validation, single in-flight send per conversation, cancellation and stale-response protection after reset.
- Failures leave committed history intact; tests use synthetic provider responses only.

## Implemented provider functions
- Real async HTTP POST `/api/chat`, non-streaming typed JSON request/response.
- Sends the full ordered history supplied by Core; validates final assistant response.
- Loopback-only configuration, reusable transport, 3-minute default deadline, cancellation and recoverable typed errors.
- Deterministic HTTP tests for payload, status/error mapping and context across turns.

## Planned functions
WinForms transcript, composer, live provider interaction and visible offline feedback (Phase 05). Model selection and file history remain optional. See [API integration](docs/API_INTEGRATION.md), [Core contracts](docs/DATA_MODEL.md) and [context management](docs/CONTEXT_MANAGEMENT.md).

## Screenshots
The professor requires **at least two authentic screenshots of the working application**. Screenshots are not available yet and must not be substituted with mockups.

## Limitations
No live LLM or Windows GUI execution has been verified. Core tests passed in Phase 03 CI; Phase 04 HTTP tests are authored and await independent CI verification. Local inference depends on Ollama and installed model; there is no cloud billing or API key in the proposed default. Manual runtime acceptance and final screenshots are later milestones.

## Author
Alaa Madi — Student number: **to be supplied and verified before final submission**.

## Project documentation
See [project overview](docs/PROJECT_OVERVIEW.md), [requirements](docs/REQUIREMENTS.md), [architecture](docs/ARCHITECTURE.md), [technical stack](docs/TECH_STACK.md), [development log](docs/DEVELOPMENT.md), [testing plan](docs/TESTING.md), [roadmap](docs/ROADMAP.md), and [final submission checklist](docs/SUBMISSION_CHECKLIST.md). Additional technical documents cover Ollama, context, security, errors, UI and user guidance.
