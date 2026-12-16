# Troubleshooting Plan

| Symptom | Investigate | Suggested next step |
|---|---|---|
| `dotnet` not found | SDK installation / PATH | Install compatible .NET desktop SDK |
| WinForms target errors | `net10.0-windows`, `UseWindowsForms`, installed workload | Verify Windows targeting support |
| NuGet restore failure | Connectivity and project package versions | Restore/check feeds; do not invent version |
| Ollama command not found | Local installation / PATH | Install official Ollama runtime |
| Connection refused at localhost:11434 | Ollama process/listener | Start Ollama and confirm port |
| Model not found | `ollama list`, selected tag | Install/select an available model |
| Replies take long | Model size, RAM, device utilization | Select smaller model, adjust finite timeout |
| Partial/incomplete JSON | `stream` setting; response schema | Use `stream=false` for MVP |
| Context forgotten | POST `messages` content/order | Verify payload includes prior turns |
| UI frozen | Await HTTP without synchronous blocking | Use `async/await`, avoid `.Wait()` |
| History reset on restart | In-memory MVP | File save optional only if implemented |
| Screenshots missing | README references only real captures | Take >=2 from running application |
| GitHub name mismatched | Assignment requires `YMH219-Chatbot` | Confirm instructor or rename with approval |

## Troubleshooting evidence
Capture safe errors (type/status only), OS/version, reproduction steps and sanitized fake input. Do not paste secret keys or private messages into logs, commits or public issues.
