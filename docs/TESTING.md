# Testing Plan and Evidence

> Planning stage only; **zero tests executed** as of Phase 01.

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
