# Architecture Decision Records

## ADR-001 — Layered structure
**Context:** Professor requires OOP and encapsulated service.  
**Options:** Single WinForms class; three small projects.  
**Decision:** App/Core/Infrastructure with test projects.  
**Rationale:** Isolates external API and enables deterministic tests.  
**Consequences:** More project files; still no enterprise dependencies.

## ADR-002 — Local LLM first
**Context:** Instructor permits local or cloud inference.  
**Options:** Ollama localhost; cloud API requiring credentials/cost.  
**Decision:** Propose Ollama, subject to actual local testing.  
**Rationale:** No paid credential and privacy can remain local.  
**Consequences:** User must install model/runtime; hardware memory and disk constrain model.

## ADR-003 — Non-streaming HTTP MVP
**Context:** Course highlights POST, async/await and JSON.  
**Options:** Non-streaming JSON response; streamed NDJSON.  
**Decision:** Use `stream=false` in first implementation.  
**Rationale:** Simpler to validate response and preserve context.  
**Consequences:** No incremental tokens; progress indicator required during inference.

## ADR-004 — Conversation commit on success
**Context:** Network errors or cancellations must not corrupt history.  
**Options:** Append user message before network; transactionally append user/assistant after valid response.  
**Decision:** Show pending message in UI, commit user+assistant on successful model response.  
**Rationale:** No duplicate or orphaned turns after failed requests.  
**Consequences:** UI must preserve original draft for retry and show pending state accurately.

## ADR-005 — In-memory history first
**Context:** Memory collection mandatory, file persistence optional.  
**Options:** JSON persistence from day one; in-memory `List<ChatMessage>` MVP.  
**Decision:** In-memory MVP, optional local JSON in Phase 06.  
**Rationale:** Deadline; avoid unnecessary file errors before basic functionality.  
**Consequences:** Restart loses history until optional persistence exists.

## ADR-006 — .NET 10 and Windows CI
**Context:** Current course environment is C#/.NET/WinForms.  
**Options:** .NET 10 with modern SDK and Windows CI; unspecified legacy target.  
**Decision:** Proposed .NET 10, verify Windows and Visual Studio compatibility in Phase 02.  
**Consequences:** Installing compatible SDK may be required.

## ADR-007 — Privacy-first logs and credentials
**Context:** Conversations may be sensitive, cloud API keys must not enter Git.  
**Decision:** Do not log user/model text, ignore secrets and local JSON conversation data. Loopback is proposed default; remote endpoints require explicit configuration and informed consent.  
**Consequences:** Troubleshooting uses sanitized metadata and safe synthetic fixtures.

## ADR-008 — Repository name discrepancy
**Context:** Assignment handout explicitly names `YMH219-Chatbot` but user-created repository is `YMH219-AI-Chatbot`.  
**Decision:** Preserve the user's actual repository during development and prominently flag naming mismatch. Do not rename without explicit user approval.  
**Consequences:** Confirm instructor acceptance or rename before submission.

## ADR-008 follow-up — Repository rename resolved
**Evidence:** The student renamed the repository to `alaamadii/YMH219-Chatbot` on 16 December 2026, matching the handout. Retain the earlier ADR for historical rationale; no naming decision is outstanding.

## ADR-009 — .NET 10 SLNX and Windows CI scaffold
**Context:** The assignment requires C# Windows Forms and reliable verifiable source; local `.NET` SDK unavailable in this workspace.
**Options:** Single WinForms project without tests, or five small projects with Windows CI.
**Decision:** `Chatbot.slnx`, three production layers, two xUnit projects, SDK baseline 10.0.100 with `latestFeature`, and `windows-latest` validation.
**Rationale:** Preserve domain independence, meaningful OOP and testability without requiring paid services.
**Consequences:** More project files; successful builds/tests must be verified in GitHub Actions and actual GUI launch on a Windows machine.

## ADR-010 — Initial WinForms shell before chatbot implementation
**Context:** Deadline is close; UI functionality must not be falsely marked complete.
**Decision:** Program.cs opens minimal MainForm with clearly labelled initialization state. Actual chat UI, context and Ollama remain Phase 03–05.
**Alternative:** Implement chat and provider in initialization, rejected because phases require independent review and evidence.
**Consequence:** A running window alone does not fulfill professor's basic chatbot requirements.

## ADR-011 — Immutable snapshots and request identity
**Context:** A failed or delayed send must not corrupt future context.  
**Decision:** Store immutable conversation snapshots, replace them only when committing a user/assistant pair; protect short state transitions with a lock and per-request object identity. Await outside the lock.  
**Consequence:** Full ordered history is copied on send/commit; appropriate for short educational chats. Clear invalidates old results and opens a fresh conversation; caller must separately cancel provider I/O. No stale completion can release a new request's busy state.

## ADR-012 — Typed failure contract and input guard
**Decision:** `ChatResult` contains either a valid assistant message or a known `ChatError`. Use a 16,000 UTF-16 code-unit per-user-message guard and nonblank model validation. Preserve all prior successful turns without silent trimming, and leave model-specific token limits to the adapter.  
**Consequence:** Infrastructure maps provider responses and errors; App maps categories to friendly feedback. Tests simulate success/failure using explicitly synthetic strings. The application guard is not an estimate of the LLM token window.

## ADR-013 — Local-only Ollama transport and ownership
**Decision:** Restrict options to HTTP(S) loopback origins without path/query/credentials; production factory disables redirects, proxies and cookies; composition root owns one reusable injected HttpClient. Default local downloaded model is qwen2.5:1.5b. Disable cloud features in Ollama itself for offline privacy.  
**Consequence:** No remote/cloud fallback. Adapter does not control a user's Ollama server or injected test handler.

## ADR-014 — Validate completed response and bound request duration
**Decision:** Send `stream=false`, require final `done: true` with nonblank assistant text, classify HTTP and transport failures without exposing provider bodies. Linked cancellation deadline defaults to three minutes and applies through response-body reading. No automatic retries.  
**Consequence:** Partial/malformed responses cannot update history. Generic 404 is not claimed to be a missing model. The App can preserve drafts and display recovery guidance.

## ADR-015 — WinForms presentation state and composition root
**Decision:** Keep a single resizable native WinForms form and independent UI-thread-owned `ChatSession` for draft, pending, status and cancellation. The Program composition root wires the real local adapter; Forms never construct provider or JSON objects. Add a Windows-targeted App test project using synthetic service fixtures.  
**Consequence:** State transitions are testable without a GUI. Actual rendering and live model remain manual checks.

## ADR-016 — Draft recovery, clear and close lifecycle
**Decision:** Disable conflicting Send/edit while waiting, show pending user message without committing it, preserve draft on error/cancel, and clear it only on success or explicit confirmed clear. Clear invalidates Core and cancels the provider; UI waits until old work settles. Normal close defers until cancellation settles; OS shutdown is not blocked.  
**Consequence:** No ghost assistant responses or duplicate context; the user may briefly wait while cancellation unwinds. Fixed model and in-memory transcript keep MVP scope small.

## ADR-017 — Explicit one-slot JSON persistence
**Decision:** Opt-in save/overwrite/load/delete in LocalAppData; versioned schema, 4 MiB limit, immutable validated archive and same-directory temporary replacement. No automatic load/save, no pending draft or provider credentials persisted.
**Consequence:** Simple classroom scope, plaintext data and ordinary deletion only. Invalid files do not mutate live history; user must review loaded settings.

## ADR-018 — Model and prompt configuration
**Decision:** Discover names from Ollama GET /api/tags, filter obvious cloud/remote names, retain current if discovery unavailable. No arbitrary manual model entry or automatic download. Changing model/system prompt starts new conversation after confirmation. Limit prompt to 4,000 UTF-16 units. 
**Consequence:** No mixed-configuration transcript; discovery does not establish chat capability or guarantee offline inference. User must disable server cloud features.

## ADR-019 — Bounded provider response bodies
**Decision:** Cap buffered success chat JSON at 4 MiB, tags at 1 MiB and inspected 404 body at 64 KiB; enforce actual stream length as well as Content-Length. Return typed InvalidResponse on oversized successful response, ProviderRejected on oversized 404. Never use partial response or trim chat context.
**Consequence:** A malicious or unexpectedly large response cannot fill unbounded buffers; valid overly large replies will be rejected. Parsing and conversation history can still allocate additional memory.

## ADR-020 — Opt-in live diagnostic and strict build
**Decision:** Build a separate console diagnostic using production adapter and Core, explicitly opt in with --confirm-local, never run it in ordinary tests. Require warning-free Release build.
**Consequence:** Students can distinguish model connectivity/recall from UI behavior. Actual live GUI and screenshot evidence remains required.

## ADR-021 — Evidence-driven final submission
**Decision:** Keep final documentation changes separate from source behavior; record verified CI logs, leave runtime and screenshot evidence incomplete until observed on a Windows machine. Author name confirmed as ALAA K M MADI; omit student number at author request without marking the instructor criterion passed.
**Consequence:** The repository documents the actual state honestly. Student must complete real model/UI verification, genuine screenshots and Classroom delivery; the student-number omission should be resolved with the instructor.
