# Testing Plan and Evidence

## Final verification — 16 December 2026

Windows 11 (build 22631), .NET SDK 10.0.402, Windows desktop runtime 10.0.13, Ollama 0.40.22, local `qwen2.5:1.5b`. Ollama server log reported `Ollama cloud disabled: true` and bound to `127.0.0.1:11434`.

`dotnet restore Chatbot.slnx` succeeded with three NU1900 advisory lookup warnings because `api.nuget.org` was unreachable. Release build succeeded with those three warnings and zero errors. The `-warnaserror` build failed on the same three NU1900 warnings; the security check was not disabled. `dotnet test Chatbot.slnx --configuration Release --no-build` passed 148/148 (App 21, Core 46, Infrastructure 81).

The opt-in `Chatbot.LiveCheck` exited 0: two actual replies, four committed messages and synthetic-code context recall. In the WinForms UI, the model answered an encapsulation question and replied `Encapsulation` to a follow-up. Stopping Ollama caused a friendly offline error with the two successful turns unchanged and the new draft preserved. Restarting Ollama and retrying produced a third assistant reply, with three user and three assistant turns. See [manual acceptance](MANUAL_ACCEPTANCE.md) and the two genuine captures in `screenshots/`. Other manual matrix cases remain unverified.

> Current verified baseline: Phase 07, 148 passing automated cases on PR and merged main. Earlier phase-specific pending statements below are historical.

## Deterministic automated tests (no real Ollama in CI)
| ID | Scenario | Expected result |
|---|---|---|
| TC-01 | Valid synthetic chat reply | Correct assistant text and role parsed |
| TC-02 | Two-turn context | POST contains old user, old assistant, new user in order |
| TC-03 | Blank or whitespace input | Validation fails, no HTTP request |
| TC-04 | Loopback connection refused | Unreachable category, app stays usable |
| TC-05 | Slow fake response | Async task and UI remain cancellable |
| TC-06 | Invalid JSON / missing message | InvalidResponse, no fake reply |
| TC-07 | Model missing HTTP 404 | ModelNotFound, actionable message |
| TC-08 | User cancellation | Cancelled, no history mutation |
| TC-09 | Turkish and Arabic messages | Unicode preserved end-to-end in JSON |
| TC-10 | Optional file history roundtrip | Stored conversation reloaded faithfully |
| TC-11 | Optional clear conversation | Prior turns omitted in next POST |

## Unit-test targets
- ChatMessage invariants and model name checks.
- Context manager sequence and snapshot immutability.
- Success/failure result construction, never fake success.
- Cancel/clear/new conversation while request pending.
- HTTP method/path/content-type/body, `stream=false`.
- HTTP 404, 429, 500, timeout, disconnect and unexpected payload mapping.

## Manual acceptance on Windows
1. Install model and Ollama, record exact versions (not secret content).
2. Start WinForms app, send safe greeting; capture real response.
3. Send follow-up depending on earlier exchange, ensure context carried.
4. Stop Ollama and send; confirm error and no application crash.
5. Check window responsiveness while model computes.
6. Verify model selection/clear/save only if implemented.
7. Capture >=2 genuine app screenshots and note OS/SDK/model.
8. Test clean checkout on another Windows machine if possible.

## Commands planned after Phase 02
```powershell
dotnet --info
dotnet restore Chatbot.slnx
dotnet build Chatbot.slnx --configuration Release --no-restore
dotnet test Chatbot.slnx --configuration Release --no-build
dotnet run --project src/Chatbot.App
```

## Evidence record format
- Date, OS, SDK and Ollama/model version
- Branch, commit, PR and CI run
- Test case and source path
- Expected vs observed outcome
- Pass / fail / blocked and reason
- Screenshots with real filenames only
- Notes on issues and fixes

## Exit criteria
Professor's mandatory functions and honest evidence first. Offline CI tests alone do not prove real model availability or Windows GUI usability.

## Phase 02 initial smoke tests
- `tests/Chatbot.Core.Tests/ArchitectureTests.cs`: assembly identity and absence of WinForms/App/Infrastructure dependencies.
- `tests/Chatbot.Infrastructure.Tests/ArchitectureTests.cs`: assembly identity and absence of WinForms/App dependencies.
- Four `[Fact]` test methods have been authored; **execution result pending CI**, so this is not a pass count.
- Commands: `dotnet restore Chatbot.slnx`, `dotnet build Chatbot.slnx -c Release --no-restore`, `dotnet test Chatbot.slnx -c Release --no-build`.
- Windows GUI and live Ollama tests are **not performed** in this phase. CI is configured to run without an LLM or API credential. After the PR opens, inspect the Checks tab and record the actual workflow conclusion.

## Phase 02 verified evidence
[Windows CI run 49729407722](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49729407722) completed with success for commit `8ed3cb3f5ad71d850014a8ad1234da2bb6b95c85` before PR #2 merged. This does not establish a manual Windows launch or live model test.

## Phase 03 Core test matrix
| Source | Coverage |
|---|---|
| `ChatMessageTests.cs` | Role/content constraints, Unicode and redacted diagnostics, input length boundary |
| `ChatResultTests.cs` | Exclusive success/failure, assistant-role requirement, unknown error rejection |
| `ConversationManagerTests.cs` | First/second ordered request, unchanged historical snapshots, immutable collection, optional system role, clear, validation, failure/retry, cancellation, concurrent send, stale completion, unexpected exception, null service result |

Synthetic `IChatService` fixtures capture ordered requests. Controlled `TaskCompletionSource` and cancellation tokens exercise in-flight state transitions without sleep-based timing or network dependency. These tests verify only Core, not JSON serialization or model intelligence.

```powershell
dotnet test tests/Chatbot.Core.Tests/Chatbot.Core.Tests.csproj --configuration Release
dotnet test Chatbot.slnx --configuration Release
```
Phase 03 local execution blocked by unavailable .NET SDK; authored tests await the Phase 03 Windows CI result. GUI and real Ollama tests remain outstanding.

## Phase 03 verified evidence
[Windows CI run 49730180739](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49730180739) completed successfully for commit `895ce4b97a192ffd14f63a01088f5494cab20ec2`, before PR #3 merged.

## Phase 04 test matrix
| Source | Coverage |
|---|---|
| `OllamaOptionsTests.cs` | Default local configuration, IPv4/IPv6/localhost, invalid URI variants, invalid timeout, transport timeout ownership |
| `OllamaChatServiceTests.cs` | HTTP POST/path/type, stream=false, role order and Unicode, two-turn manager-to-HTTP context, retry after failure, malformed/incomplete responses, status mapping including model/endpoint 404 distinction, network/unexpected failure, invalid input, caller cancellation, request and body deadlines |

The tests use injected fake handlers and synthetic JSON. No real HTTP/network/model, no user secrets. Controlled cancellation and bounded waits avoid unbounded test hangs. Run:
```powershell
dotnet test tests/Chatbot.Infrastructure.Tests/Chatbot.Infrastructure.Tests.csproj --configuration Release
dotnet test Chatbot.slnx --configuration Release
```
Local SDK unavailable, Phase 04 Windows CI pending. The separate manual PowerShell Ollama smoke test in [LLM_CONFIGURATION.md](LLM_CONFIGURATION.md) verifies server capability, not the application. Phase 05 requires actual desktop/model verification.

## Phase 04 verified evidence
[Windows CI run 49741470541](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49741470541) completed successfully for commit `2b455da0aa4b98cf2eda16aac3d052b76e1dafd9`, before PR #4 merged.

## Phase 05 App presentation tests
`tests/Chatbot.App.Tests/ChatSessionTests.cs` contributes 17 authored fact/theory cases. Coverage: valid pending/send, duplicate suppression, Unicode draft, failed send preserves history/draft and retry has no duplicates, cancel, clear during active/committed conversation, late response discard, close cancellation, blank/oversized draft, friendly failure mapping and blank model rejection. Uses synthetic service fixtures and controlled task completion. No real controls or network exercised.
```powershell
dotnet test tests/Chatbot.App.Tests/Chatbot.App.Tests.csproj --configuration Release
dotnet test Chatbot.slnx --configuration Release
```
The App test project targets net10.0-windows and is included in the existing Windows CI. Local .NET SDK unavailable; Phase 05 CI pending. These tests do not prove GUI functionality.

## Phase 05 manual acceptance matrix (not yet executed)
| Case | Expected observation |
|---|---|
| Launch after Ollama setup | Chat window, fixed local model, empty transcript, Send disabled |
| Send actual study question | Pending text and progress, then real role-labeled reply and cleared input |
| Follow-up | Actual answer referring to previous turn |
| Ollama stopped | Friendly error, draft retained, old transcript intact; restart and retry |
| Cancel active request | Cancellation status, preserved draft and no fake reply |
| Clear active request | Confirmation, empty transcript/draft, old completion ignored |
| Close while active | Cancellation, normal closure after cleanup |
| Keyboard / resize / DPI / Unicode | Enter and Shift+Enter, readable Arabic/Turkish, copy and wrap; no clipping |
| Screenshots | At least two genuine Windows captures of real conversation/error state |

Record actual observed outcome, OS/SDK/model version and any faults; no pass inferred from code or CI.

## Phase 05 verified evidence
[Windows CI 49742524390](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49742524390) succeeded for commit `9a042f450191cd1ec696b1a7956bced0dcae7f5c` before PR #5 merged.

## Phase 06 optional features
31 new authored fact/theory cases (not a pass count):
| Tests | Coverage |
|---|---|
| ConversationArchiveTests | Pair/role/model/prompt validation, immutable copy, restored context and idle guard |
| JsonConversationStoreTests | Unicode/schema round-trip, replace/cancel, invalid/oversize, delete isolation |
| OllamaModelCatalogTests | GET path, filtered/deduplicated names, empty, malformed, network/cancel behavior |
| ChatSessionOptionsTests | Discovered selection/reset, save/load/delete, failed load preserves state, cancel blocks overlap |

No genuine user data; temporary directories cleaned by tests, fake HTTP handlers only. Phase 06 CI pending, no local SDK. Run `dotnet test Chatbot.slnx --configuration Release` on Windows.

Manual checks: with cloud-disabled Ollama, fetch installed model tags, select one and send actual request; change system prompt and verify it influences a real response; explicitly save sample conversation, restart and load, send follow-up; clear current chat, load saved copy, delete saved copy; verify corrupt/missing file recovery without current-state loss. Use only synthetic study text. Capture genuine screenshots during final Windows demonstration.

## Phase 06 verified and Phase 07 regression coverage
[Windows CI run 49743504187](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49743504187) passed 142 cases (21 App, 46 Core, 75 Infrastructure), build 0 warnings/errors. Phase 07 adds six test cases in `OllamaResponseBoundsTests.cs`: declared oversized chat, actual oversized chat with absent or misleading length, exact-limit valid body, oversized catalog and oversized 404. Existing timeout and cancellation tests remain. CI builds with -warnaserror. New results pending. The opt-in CLI and [manual acceptance matrix](MANUAL_ACCEPTANCE.md) require a real configured runtime and user observation.

## Phase 07 verified results and Phase 08
The actual [PR #7 CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49744345343) and [merged main CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49745023956) succeeded. Both ran all 148 test cases (21 App, 46 Core, 81 Infrastructure), no failures/skips and zero build warnings/errors, .NET SDK 10.0.405. The six new response-limit cases passed. Phase 08 is documentation and evidence collection; its own CI remains to be observed. The external live-model diagnostic and manual Windows matrix are not run in CI and remain open.
