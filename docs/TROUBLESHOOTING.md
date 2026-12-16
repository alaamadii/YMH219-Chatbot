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
| Repository link broken after rename | Repository now uses `YMH219-Chatbot` | Update clone remotes and bookmarked URLs |

## Troubleshooting evidence
Capture safe errors (type/status only), OS/version, reproduction steps and sanitized fake input. Do not paste secret keys or private messages into logs, commits or public issues.

## Phase 02 build issues
Verify `dotnet --list-sdks` resolves stable 10.0 SDK, Windows Forms workload and NuGet restore. Use `dotnet restore Chatbot.slnx` before release build; inspect the first actual build error instead of guessing. On non-Windows hosts cross-targeting may compile but cannot run the Windows GUI. Check the PR's Windows GitHub Actions logs for actual results.

## Phase 04 adapter troubleshooting
Recognized model-not-found JSON on HTTP 404 maps to `ModelNotFound`; a general 404, redirect, throttle or other HTTP rejection maps to `ProviderRejected`. A timeout may occur while reading the body, not only waiting for headers. Confirm local-only Ollama settings, installed model tag and exact endpoint. To isolate the runtime, run the manual API smoke test in `LLM_CONFIGURATION.md`; do not copy real personal prompts into logs.

## Phase 05 desktop troubleshooting
- Send disabled: type nonblank text within 16,000 UTF-16 units; wait for existing work to finish.
- Reply waiting: check local Ollama, model installation and memory. Cancel keeps the draft.
- Connection error: start Ollama, confirm model via ollama list and resend the draft.
- Clear waiting: the active request is cancelled and must settle before a new send; late replies are not committed.
- Close waiting: normal close waits for active cancellation to unwind (the adapter has a finite deadline).
- Text or sizing issues: record actual Windows/DPI, resize and report reproduction before claiming visual acceptance.

## Phase 06 options
Model list unavailable: start Ollama and reopen Options; current model remains unverified. If a reported tag rejects chat, choose a compatible downloaded model. Save/load uses one unencrypted slot in LocalAppData; missing or invalid files show safe feedback and leave current history intact. Delete saved copy is distinct from Clear. Archive files over 4 MiB are rejected; save a shorter conversation.
