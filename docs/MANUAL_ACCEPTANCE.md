# Manual Windows and Ollama acceptance

**Status:** Partially executed on 16 December 2026. Unobserved cases remain open.

## Observed final checks

Windows 11 build 22631, .NET SDK 10.0.402, Ollama 0.40.22, `qwen2.5:1.5b`; server log confirmed cloud disabled. M01â€“M04 passed: app launched, actual answer received, follow-up answered `Encapsulation`, and offline failure preserved two prior turns plus draft. After restart, retry succeeded with three user/assistant pairs and no duplicate failed turn. M05â€“M11 were not completed. Genuine captures: `screenshots/conversation-context.png` and `screenshots/offline-error.png`.

## Environment record
- Date / tester:
- Git commit:
- Windows version / DPI:
- .NET SDK (dotnet --version):
- Ollama version (ollama --version):
- Model tag and cloud-disabled configuration confirmation:
- Machine notes / observed failures:

## Prepare
Use the latest reviewed branch. Install .NET 10 and Ollama, disable server cloud features and restart as described in [LLM configuration](LLM_CONFIGURATION.md), then download the model. Initial download requires internet.
```powershell
dotnet restore Chatbot.slnx
dotnet build Chatbot.slnx --configuration Release --no-restore -warnaserror
dotnet test Chatbot.slnx --configuration Release --no-build
ollama list
dotnet run --project tools/Chatbot.LiveCheck --configuration Release -- --confirm-local
dotnet run --project src/Chatbot.App --configuration Release
```
The live check uses the real C# transport, model catalog and conversation manager. It sends two synthetic prompts. Exit 0 means actual replies and recall observed, 1 means usage/discovery/request failure, 2 means replies received but recall check failed, 130 means caller cancelled a request. It does not prove server cloud mode or UI behavior, and never runs automatically in CI. Do not pass --confirm-local before verifying the local configuration.

## Acceptance matrix
| ID | Action | Expected observation | Actual / status |
|---|---|---|---|
| M01 | Launch app | Empty transcript, default model, no crash | Passed on 16 December 2026 |
| M02 | Send â€œMy study topic is encapsulation. Explain briefly.â€‌ | Actual assistant reply; pending state ends | Passed on 16 December 2026 |
| M03 | Ask â€œWhich topic did I mention?â€‌ | Real reply demonstrates context | Passed on 16 December 2026 |
| M04 | Stop Ollama normally, send again, restart and retry | Friendly error, draft/history retained, retry succeeds without duplicate turn | Passed on 16 December 2026 |
| M05 | Cancel a pending reply | No stale/fake reply; preserved draft | Not run |
| M06 | Confirm Clear with an active or completed chat | No prior committed context or ghost reply | Not run |
| M07 | Resize window, Enter/Shift+Enter, copy text, try Turkish/Arabic input | Readable UI, controls and text behave correctly | Not run |
| M08 | Refresh installed models; choose one and set a short system prompt | Confirmation/reset, actual selected-model request | Not run |
| M09 | Save sample, restart, load and ask follow-up | Restored committed turns and context, no implicit load | Not run |
| M10 | Clear current chat, reload saved copy, then delete copy | Clear and delete are separate operations; missing file handled | Not run |
| M11 | Close during request | Normal close/cancellation, no crash | Not run |

## Submission evidence
Capture at least two genuine screenshots of the running Windows app: one actual conversation with assistant response and one follow-up or offline error/recovery. Use non-sensitive example text, no secrets or private data. Put screenshots under `docs/screenshots/`, link in README only after files exist, and record filename, scenario, commit and date. The handout requests the student number; it is intentionally omitted from README at the author's direction. No fabricated images or model output.
