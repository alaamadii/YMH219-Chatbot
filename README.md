# YMH219 Chatbot — LLM Desktop Application

**Course:** Nesne Tabanlı Programlama (YMH 219)  
**Assignment:** Chatbot with LLMs  
**Submission deadline:** 20 December 2026  
**Repository:** https://github.com/alaamadii/YMH219-Chatbot

## Current status
**Phase 07: Quality and verification.** Phase 06 merged after [Windows CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49743504187) passed all 142 automated cases. Phase 07 adds bounded Ollama responses, regression tests, stricter CI and an optional live C# diagnostic. Actual Phase 07 CI and Windows/live-model acceptance remain separate.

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
  Chatbot.App.Tests/
tools/
  Chatbot.LiveCheck/
docs/
.github/workflows/dotnet.yml
```

## Setup and run — Windows
Install a stable **.NET 10 SDK** and a Windows Forms-capable Visual Studio environment. Phase 02–06 Windows CI verified restore, build and tests; Phase 07 CI and manual launch are separate:
```powershell
git clone https://github.com/alaamadii/YMH219-Chatbot.git
cd YMH219-Chatbot
dotnet --info
dotnet restore Chatbot.slnx
dotnet build Chatbot.slnx --configuration Release -warnaserror
dotnet test Chatbot.slnx --configuration Release
```
Before launching the chatbot, install [Ollama for Windows](https://ollama.com/download/windows), disable cloud features and pull the model:
```powershell
ollama --version
ollama pull qwen2.5:1.5b
ollama list
```
See [LLM configuration and manual smoke test](docs/LLM_CONFIGURATION.md) for local-only setup. Ensure Ollama is running with cloud features disabled. To optionally check the actual C# adapter and context using synthetic prompts, run:
```powershell
dotnet run --project tools/Chatbot.LiveCheck --configuration Release -- --confirm-local
```
The diagnostic does not test WinForms. Then launch from the repository root:
```powershell
dotnet run --project src/Chatbot.App --configuration Release
```
Enter a non-sensitive study question, press Send, then ask a follow-up. For offline recovery, stop Ollama, send again, observe the error and retry after restarting. See [User Guide](docs/USER_GUIDE.md).

## Implemented Core functions
- Immutable user/assistant/system messages and typed success/error results.
- A conversation manager that sends a read-only snapshot of all prior successful turns plus the pending message to an injected `IChatService`.
- Input validation, single in-flight send per conversation, cancellation and stale-response protection after reset.
- Failures leave committed history intact; tests use synthetic provider responses only.

## Implemented provider functions
- Real async HTTP POST `/api/chat`, non-streaming typed JSON request/response.
- Sends the full ordered history supplied by Core; validates final assistant response.
- Loopback-only configuration, reusable transport, 3-minute default deadline, cancellation and recoverable typed errors.
- Deterministic HTTP tests for payload, status/error mapping and context across turns; byte limits of 4 MiB for chat, 1 MiB for tags and 64 KiB for inspected 404 errors.

## Implemented desktop functions
- Responsive resizable native WinForms window, role-labeled selectable transcript and multiline message input.
- Send button / Enter; Shift+Enter for newline. Pending message, progress indicator, cancellation and retry without losing draft.
- Explicit clear confirmation, ordered committed context and friendly error status. Default model `qwen2.5:1.5b` at localhost:11434.
- Real provider composition, not a scripted chatbot. Presentation state tests use synthetic fixtures only.

## Optional enhancements
- Options → Model and system prompt: fetch Ollama's reported local model names, select one and set an optional instruction (max 4,000 UTF-16 units). Changing either starts a new conversation after confirmation.
- Options → Save local copy / Load saved copy / Delete saved copy: one versioned JSON archive under `%LocalAppData%/YMH219-Chatbot/conversation.json`. Save explicitly overwrites the previous slot; no automatic save or load. Draft/pending turns are excluded. The file is **unencrypted**: do not save sensitive text. Clear only affects current chat; delete saved copy separately.
- Invalid or oversized archives do not replace current history. A restored model is not automatically verified; review loaded settings before sending.

See [history contract](docs/CONVERSATION_STORAGE.md), [UI design](docs/UI_DESIGN.md), [API integration](docs/API_INTEGRATION.md) and [Core contracts](docs/DATA_MODEL.md).

## Screenshots
The professor requires **at least two authentic screenshots of the working application**. Screenshots are not available yet and must not be substituted with mockups.

## Limitations
No live LLM or Windows GUI execution has been verified. Core, HTTP and presentation tests passed in Phase 06 CI (142 cases); Phase 07 results must be checked separately. Local inference depends on Ollama and installed model; there is no cloud billing or API key in the proposed default. Manual runtime acceptance and final screenshots are later milestones.

## Author
Alaa Madi — Student number: **to be supplied and verified before final submission**.

## Project documentation
See [project overview](docs/PROJECT_OVERVIEW.md), [requirements](docs/REQUIREMENTS.md), [architecture](docs/ARCHITECTURE.md), [technical stack](docs/TECH_STACK.md), [development log](docs/DEVELOPMENT.md), [testing plan](docs/TESTING.md), [roadmap](docs/ROADMAP.md), and [final submission checklist](docs/SUBMISSION_CHECKLIST.md). See also [quality report](docs/QUALITY_REPORT.md) and [manual acceptance](docs/MANUAL_ACCEPTANCE.md). Additional documents cover Ollama, context, security, errors, UI and user guidance.

## Responsible use
Use for lawful learning and experimentation. Model answers may be inaccurate; avoid entering personal or secret data. A local endpoint is not by itself proof of offline inference: use a downloaded model and disable Ollama cloud features.
