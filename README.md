# YMH219 Chatbot — LLM Desktop Application

**Course:** Nesne Tabanlı Programlama (YMH 219)  
**Assignment:** Chatbot with LLMs  
**Submission deadline:** 20 December 2026  
**Repository:** https://github.com/alaamadii/YMH219-Chatbot

## Current status
**Phase 03: Core domain and conversation management.** The independent Core layer now implements immutable role-based messages, validated requests, ordered in-memory conversation history and asynchronous service coordination. Phase 02 was merged and its Windows CI passed. The current WinForms window is still informational; real Ollama communication and chat UI are not implemented yet.

## Technology
- C# / .NET 10; Windows Forms desktop application.
- Independent Core (`net10.0`) and Infrastructure (`net10.0`) projects.
- xUnit 2.9.3, xunit.runner.visualstudio 3.1.4 and Microsoft.NET.Test.Sdk 17.14.1 (Phase 02 Windows restore/build/tests passed).
- Windows GitHub Actions build-and-test CI.
- Planned Phase 04 provider: local Ollama (not installed/verified as part of this repository).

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
Install a stable **.NET 10 SDK** and a Windows Forms-capable Visual Studio environment. The Phase 02 Windows CI verified restore, build and tests; the manual launch and Phase 03 checks are separate:
```powershell
git clone https://github.com/alaamadii/YMH219-Chatbot.git
cd YMH219-Chatbot
dotnet --info
dotnet restore Chatbot.slnx
dotnet build Chatbot.slnx --configuration Release
dotnet test Chatbot.slnx --configuration Release
dotnet run --project src/Chatbot.App
```
The current shell is informational. Ollama and its model will be separate prerequisites after later phases.

## Implemented Core functions
- Immutable user/assistant/system messages and typed success/error results.
- A conversation manager that sends a read-only snapshot of all prior successful turns plus the pending message to an injected `IChatService`.
- Input validation, single in-flight send per conversation, cancellation and stale-response protection after reset.
- Failures leave committed history intact; tests use synthetic provider responses only.

## Planned functions
Actual LLM replies, WinForms transcript and composer, async HTTP POST/JSON and offline feedback are Phase 04–05. Model selection and file history remain optional. See [Core contracts](docs/DATA_MODEL.md) and [context management](docs/CONTEXT_MANAGEMENT.md).

## Screenshots
The professor requires **at least two authentic screenshots of the working application**. Screenshots are not available yet and must not be substituted with mockups.

## Limitations
No live LLM or Windows GUI execution has been verified. Core behavior is covered by authored tests; Phase 03 CI must pass before treating them as verified. Local inference depends on Ollama and installed model; there is no cloud billing or API key in the proposed default. Manual runtime acceptance and final screenshots are later milestones.

## Author
Alaa Madi — Student number: **to be supplied and verified before final submission**.

## Project documentation
See [project overview](docs/PROJECT_OVERVIEW.md), [requirements](docs/REQUIREMENTS.md), [architecture](docs/ARCHITECTURE.md), [technical stack](docs/TECH_STACK.md), [development log](docs/DEVELOPMENT.md), [testing plan](docs/TESTING.md), [roadmap](docs/ROADMAP.md), and [final submission checklist](docs/SUBMISSION_CHECKLIST.md). Additional technical documents cover Ollama, context, security, errors, UI and user guidance.
