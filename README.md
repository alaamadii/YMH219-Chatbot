# YMH219 Chatbot — LLM Desktop Application

**Course:** Nesne Tabanlı Programlama (YMH 219)  
**Assignment:** Chatbot with LLMs  
**Submission deadline:** 20 December 2026  
**Repository:** https://github.com/alaamadii/YMH219-Chatbot

## Current status
**Phase 02: project initialization scaffold prepared.** The .NET 10 solution, minimal Windows Forms desktop window, Core/Infrastructure layer projects, initial architecture smoke tests and GitHub Actions workflow are added in a feature branch. **No real chatbot interaction, conversation context, or Ollama API communication is implemented yet.**

## Technology
- C# / .NET 10; Windows Forms desktop application.
- Independent Core (`net10.0`) and Infrastructure (`net10.0`) projects.
- xUnit 2.9.3, xunit.runner.visualstudio 3.1.4 and Microsoft.NET.Test.Sdk 17.14.1 (**configured versions; restore verification pending**).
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
Install a stable **.NET 10 SDK** and a Windows Forms-capable Visual Studio environment. Commands below require validation on Windows and do not imply the chat features work:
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

## Planned functions
Actual LLM message/reply, role-based ordered context, async HTTP POST and JSON handling, offline errors, optional custom system prompt/model selection/file history. **These are not yet implemented.**

## Screenshots
The professor requires **at least two authentic screenshots of the working application**. Screenshots are not available yet and must not be substituted with mockups.

## Limitations
No live LLM or Windows GUI execution has been verified in this phase. Local inference depends on Ollama and installed model; there is no cloud billing or API key in the proposed default. Manual runtime acceptance and final screenshots are later milestones.

## Author
Alaa Madi — Student number: **to be supplied and verified before final submission**.

## Project documentation
See [project overview](docs/PROJECT_OVERVIEW.md), [requirements](docs/REQUIREMENTS.md), [architecture](docs/ARCHITECTURE.md), [technical stack](docs/TECH_STACK.md), [development log](docs/DEVELOPMENT.md), [testing plan](docs/TESTING.md), [roadmap](docs/ROADMAP.md), and [final submission checklist](docs/SUBMISSION_CHECKLIST.md). Additional technical documents cover Ollama, context, security, errors, UI and user guidance.
