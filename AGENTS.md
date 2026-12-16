# Agent Instructions — YMH219 AI Chatbot

## Mission and source of truth
Build an educational C#/.NET Windows Forms LLM chatbot with real model integration, maintained conversation context, and an encapsulated chat service. The professor's assignment handout is authoritative for requirements; `docs/REQUIREMENTS.md` is its traceable transcription. Deadline: **20 December 2026**. Separate mandatory work from optional enhancements and engineering preferences.

## Git and delivery
- Read all relevant `docs/*.md` before implementation.
- One branch and PR per phase, from the latest merged main. Never commit directly to main, merge PRs, enable auto-merge, force-push, or modify unrelated work.
- Use meaningful commits reflecting progress. Preserve user changes. Report exact PR URL and actual test results.
- Repository has been renamed to the instructor-specified `YMH219-Chatbot`; always use its current GitHub URL.
- GitHub and Google Classroom both required. README must include at least two **genuine** application screenshots, technology/packages, run instructions, capabilities/limitations, student name and number. Do not invent the student number.

## Architecture
- `Chatbot.App` (WinForms) owns presentation, `Chatbot.Core` owns models/context/interfaces, `Chatbot.Infrastructure` owns Ollama HTTP/JSON and optional persistence.
- No HTTP or provider JSON parsing in the form; `IChatService` exposes async request handling with `CancellationToken`.
- Store conversation as ordered messages with roles; send prior context with each chat request and append assistant messages only on successful responses.
- Use reusable `HttpClient`, HTTP POST and `System.Text.Json`. Automated tests fake HTTP without a real LLM. Never claim live model testing until done.
- No fabricated LLM responses, pretend connectivity, fake screenshots, hardcoded secrets, or silent error swallowing. User-visible errors must be understandable and recoverable.
- Keep complexity proportional to course; complete mandatory MVP before optional model switching, system prompts or persistence.

## Privacy and safety
- Local Ollama preferred to avoid cloud API credentials, but model installation is separate. Explain that endpoint privacy depends on actual configuration.
- Never commit credentials, conversations, chat logs, or model files. No raw user messages in diagnostic logs.
- Avoid harmful/abusive functionality, respect model/provider usage restrictions, and disclose limitations.

## Documentation and testing
- Markdown technical documentation in English under `docs/`, kept consistent with actual code; README and AGENTS stay in root.
- Update requirements, architecture, decisions, development log, testing, roadmap and submission checklist on each phase.
- Use .NET 10 only after verifying compatible SDK and Windows targeting; Windows CI can verify builds if local tooling is unavailable.
- Run restore/build/tests when possible and distinguish local execution, CI, manual Windows GUI test, and live Ollama test.
- Stop after the assigned phase; report changes, commit, PR, evidence, blockers, and outstanding verification.

## Phase 02 implementation baseline
The solution contains Chatbot.App, Chatbot.Core, Chatbot.Infrastructure, Chatbot.Core.Tests, and Chatbot.Infrastructure.Tests. Do not represent the initial WinForms shell as a working LLM chat. Check GitHub Actions before claiming build/test success.

## Phase 03 Core baseline
`Chatbot.Core` now owns immutable message/result/conversation types, `IChatService`, validation and `ConversationManager`. Keep the service signature and typed failures consistent with `docs/DATA_MODEL.md`. Commit user/assistant pairs only on success; `Clear()` invalidates old requests but the App must cancel its own token to stop provider I/O. Do not replace real model integration with the synthetic test service. Phase 02 CI run 49729407722 passed; Phase 03 needs independent verification.

## Phase 04 provider baseline
PR #3 Windows CI succeeded. `OllamaChatService` is the actual `IChatService` implementation. Phase 05 must compose a reusable `OllamaHttpClientFactory.Create()` client, default `OllamaOptions`, manager and WinForms UI; cancel on close/clear, dispose client appropriately, map typed failures without exposing provider text. Keep loopback-only and document downloaded model/cloud disable. No real live model/GUI evidence yet.

## Phase 05 desktop baseline
PR #4 Windows CI succeeded. The real composition root is `Program.Main`; `ChatSession` owns UI-thread presentation state/caller cancellation, `MainForm` renders native controls and `ChatErrorText` maps typed failures. Preserve draft recovery and clear/close semantics; App tests are synthetic and not GUI tests. Do not add optional features at the expense of mandatory Windows/live-model checks, student number and genuine screenshots.

## Phase 06 enhancement baseline
PR #5 Windows CI passed. Preserve explicit one-slot archive privacy/validation; no implicit save/load, no raw file logging, no remote API. Model selection comes from local GET /api/tags; server cloud disable remains mandatory. Optional settings reset after confirmation, load validates before mutation. Next priority is final real Windows/model validation and submission evidence, not extra features.

## Phase 07 quality baseline
PR #6 merged; actual Windows CI run 49743504187 passed 142 cases. Preserve response byte limits and cancellation; strict CI is required. The optional Chatbot.LiveCheck tool must never be run automatically or treated as GUI proof. Final phase must record actual evidence, not invent screenshots, student number or model replies.

## Phase 08 handoff
PR #7 merged and main Windows CI run 49745023956 passed 148 tests. Phase 08 is final documentation; author display name is ALAA K M MADI. Student requested name only, so do not add a number without permission (instructor requirement remains unresolved). Local Codex/student should run actual Windows and Ollama checks, capture genuine screenshots under docs/screenshots/, update evidence and README only for observed results, then push a feature branch and open a PR; never merge automatically. No extra features or fictitious evidence.
