# User Guide — Planned

> Application and Ollama integration are **not implemented** during Phase 01.

## Prerequisites
- Windows with a compatible .NET desktop SDK/runtime (version to verify).
- Visual Studio with .NET desktop development workload, or `dotnet` CLI/VS Code for source.
- Ollama and a model installed locally (planned; see `LLM_CONFIGURATION.md`).
- Adequate free memory/storage and model-download internet connection.

## Planned setup
```powershell
git clone https://github.com/alaamadii/YMH219-AI-Chatbot.git
cd YMH219-AI-Chatbot
dotnet --info
dotnet restore Chatbot.slnx
dotnet build Chatbot.slnx -c Release
dotnet run --project src/Chatbot.App
```

## Ollama preparation (planned)
```powershell
ollama --version
ollama list
ollama pull qwen2.5:1.5b
```
Model tag and available storage/RAM need verification. `ollama list` must show the intended model before use. If local server is stopped, start Ollama and retry.

## Planned usage
Enter message, Send, view actual reply; then ask follow-up using retained context. On errors check status, keep draft and retry. Optional settings allow model/role and optional history save, if implemented.

## Limitations
No app exists yet. Model installation is not automatic. Local inference performance depends on machine. Chats are in-memory until optional persistence is developed. No cloud deployment or guarantee of model correctness.
