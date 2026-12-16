# User Guide — Planned

> Phase 04 has a real Ollama adapter in Infrastructure, but the desktop shell is not wired to it. Interactive chat remains Phase 05.

## Prerequisites
- Windows with a compatible .NET desktop SDK/runtime (version to verify).
- Visual Studio with .NET desktop development workload, or `dotnet` CLI/VS Code for source.
- Ollama and a model installed locally (planned; see `LLM_CONFIGURATION.md`).
- Adequate free memory/storage and model-download internet connection.

## Planned setup
```powershell
git clone https://github.com/alaamadii/YMH219-Chatbot.git
cd YMH219-Chatbot
dotnet --info
dotnet restore Chatbot.slnx
dotnet build Chatbot.slnx -c Release
dotnet run --project src/Chatbot.App
```

## Ollama preparation (manual prerequisite)
```powershell
ollama --version
ollama list
ollama pull qwen2.5:1.5b
```
Model tag and available storage/RAM need verification. `ollama list` must show the intended model before use. If local server is stopped, start Ollama and retry.

## Planned usage
Enter message, Send, view actual reply; then ask follow-up using retained context. On errors check status, keep draft and retry. Optional settings allow model/role and optional history save, if implemented.

## Limitations
Only a WinForms initialization shell exists; model installation is not automatic. Local inference performance depends on machine. Chats are in-memory until optional persistence is developed. No cloud deployment or guarantee of model correctness.

## Phase 02 expected startup
On Windows with a compatible .NET 10 SDK: clone the renamed repository, `dotnet restore Chatbot.slnx`, `dotnet build Chatbot.slnx -c Release`, `dotnet test Chatbot.slnx -c Release`, then `dotnet run --project src/Chatbot.App`. A minimal informational window should appear; it does **not** send messages. These commands have not been executed locally and need actual Windows verification.

Before sending personal text, configure a downloaded local model and disable cloud features in Ollama. See [local configuration and direct API smoke test](LLM_CONFIGURATION.md). These instructions do not claim a working desktop chat until Phase 05 and real testing.
