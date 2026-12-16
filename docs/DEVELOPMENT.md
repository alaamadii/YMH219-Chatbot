# Development Log

## 16 December 2026 — Phase 01 planning
- Repository was initially `alaamadii/YMH219-AI-Chatbot`; the student subsequently renamed it to the required `alaamadii/YMH219-Chatbot`.
- Initial repository had no commits. A minimal bootstrap README was added to the default branch solely to make branch and PR creation possible; all subsequent planning changes are intended for `docs/project-planning`.
- Planning content includes requirements mapped from professor handout, proposed Ollama contract, role-aware context management, UI, testing, security and submission roadmap.
- No C# source, Ollama installation, real API calls, restore/build/test, Windows execution or screenshots have been produced in this phase.
- Next gate: approve/merge planning PR, then Phase 02 project and CI scaffolding.
- After PR creation, record PR number/commit and verify changed-file listing; never claim a check passed without actual run.

## 16 December 2026 — Phase 02 initialization
- Verified PR #1 is merged into main, repository is public, and the name now matches the professor's requirement.
- Prepared `chore/initialize-project` with `Chatbot.slnx`, three production projects, two xUnit projects, root SDK/shared-build configuration, the minimal WinForms form and Windows GitHub Actions.
- Added four deterministic architectural smoke tests: correct assembly names and forbidden dependency checks.
- No chat messages, model calls, API JSON mapping, history, persistence or functional UI implemented.
- Local `.NET` SDK is absent in the current execution environment; **restore, build, test execution and Windows GUI launch have not been performed locally**. CI result pending PR creation and GitHub run.
- Next: review CI; do not merge until actual Windows restore/build/tests have passed. Phase 03 will implement Core message models and ordered context.

## 16 December 2026 — Phase 02 verification and Phase 03 Core
- Verified PR #2 merged at `e388e0da901c42e7721de5afbef9bcf2e99a7ca9` and [Windows CI run 49729407722](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49729407722) succeeded.
- Implemented `MessageRole`, immutable `ChatMessage`, `Conversation`, `ChatError`, `ChatResult`, `IChatService`, `MessageValidator` and `ConversationManager` in Core.
- Added tests for input/role invariants, complete context, Unicode, read-only snapshots, provider failures/retries, cancellation, busy-state protection and clear/stale-response handling.
- No HTTP, JSON, WinForms changes, model setup, persistence, real model responses or screenshots in this phase.
- The local workspace has no .NET SDK, so Phase 03 build/test results require Windows CI. No local pass count is asserted.
- Next: Phase 04 implements real Ollama HTTP/JSON and isolated HTTP-handler tests after Phase 03 review/CI.

## Phase 03 verification and Phase 04 implementation
- Verified PR #3 merged into main at `1369af19a53c63ba1c73fcc8415b6df85dd138b0` and [Windows CI 49730180739](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49730180739) succeeded.
- Reviewed official Ollama chat/error/local-only documentation and confirmed the default model tag.
- Implemented `OllamaOptions`, `OllamaHttpClientFactory`, internal wire DTOs and `OllamaChatService` with real HTTP/JSON, deadline, cancellation and typed error mapping.
- Authored deterministic tests for options, actual HTTP body/roles/context, invalid responses, HTTP errors, transport/cancellation and response read timeout. No changes to WinForms.
- Workspace lacks both .NET SDK and Ollama. Phase 04 CI and real model verification are separate outstanding gates; no real output or pass count claimed.
- Next: compose adapter into WinForms, run live local model and capture genuine screenshots.

## Phase 04 verification and Phase 05 implementation
- Verified PR #4 merged at `95bdb24a2cd72990af633935d1898bc1947b66c4` and [Windows CI 49741470541](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49741470541) succeeded.
- Replaced informational MainForm with native responsive chat UI. Program composes production local Ollama service, Core manager and App session.
- Added ChatSession state, typed error text, pending user display, send/cancel/clear, draft preservation, close cancellation and keyboard actions.
- Added Windows-targeted Chatbot.App.Tests to the solution, testing session state with synthetic IChatService, no model or UI automation.
- Updated technical documents and user/manual acceptance instructions. No fabricated screenshot or model output.
- Local Linux workspace has no .NET SDK/Windows GUI/Ollama; Phase 05 CI, human Windows/live model testing and authentic screenshots are outstanding.

## Phase 05 verification and Phase 06 enhancements
- Verified PR #5 merged at `b25e0862d0640001d24d6a69e3def71768f37f55` and [Windows CI 49742524390](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49742524390) succeeded.
- Added validated archive/model contracts, idle manager export/restore, JSON local store and real tags catalog.
- Added Options menu and settings dialog, explicit file confirmations, utility busy/cancellation and cleanup. No automatic persistence or endpoint changes.
- Authored 31 new tests across Core, Infrastructure and App, using only synthetic content and temporary directories.
- Local Linux workspace lacks .NET SDK, Ollama and Windows GUI; actual Phase 06 CI and live/manual results remain separate.
- Next: focused quality gate and final submission, including authentic screenshots and student number.

## Phase 06 verification and Phase 07 quality
- Verified PR #6 merge at `89a65e4499a55882eac2c7be2bc70464000db95f` and [Windows CI run](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49743504187): 142 passed with zero build warnings/errors.
- Added bounded JSON reader used by chat, tags and 404 classification; reject oversize without logging or truncation. Six new regression cases; CI treats build warnings as errors.
- Added optional live diagnostic that uses production transport and sends two synthetic prompts only on explicit confirmation; no test double, no automatic pull, no automated live inference.
- Updated documentation and acceptance matrix; local .NET SDK, Windows GUI and Ollama unavailable, so new CI and runtime evidence remain outstanding.

## Phase 07 verification and Phase 08 final documentation
- PR #7 merged at `a8fdcfecd77aef641de65050f345230de0b295c5`. Verified [PR CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49744345343) and [main CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49745023956): 148 tests passed, zero build warnings/errors/failures/skips.
- Reviewed tracked source and documentation, prepared final README with confirmed author name, final report, oral guide, screenshot instructions and updated acceptance/checklist/roadmap.
- No source code changed in Phase 08. The actual screenshots and real model/GUI evidence will be collected locally by the student. Student number omitted by request; instructor criterion remains unresolved. No Classroom submission claimed.
