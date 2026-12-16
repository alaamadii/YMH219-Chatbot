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
