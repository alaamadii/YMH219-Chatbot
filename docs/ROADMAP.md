# Development Roadmap — Deadline 20 December 2026

| Phase | Branch | Deliverable | Status |
|---|---|---|---|
| 01 — Planning | `docs/project-planning` | Accurate professor requirements and detailed Markdown docs | Merged — PR #1 |
| 02 — Initialization | `chore/initialize-project` | Five .NET projects, WinForms shell, CI/test framework | Merged — PR #2, Windows CI passed |
| 03 — Core | `feat/core-domain` | Message models, interfaces, context manager, validator | Merged — PR #3, Windows CI passed |
| 04 — Ollama API | `feat/ollama-integration` | Real async POST, JSON parsing, error tests | Merged — PR #4, Windows CI passed; live test pending |
| 05 — WinForms UI | `feat/chatbot-ui` | Send/receive, transcript, context, failure states | Merged — PR #5, Windows CI passed; live test pending |
| 06 — Enhancements | `feat/conversation-history` | Optional persistence, system role, model choice, clear | Merged — PR #6, 142 automated cases passed; live test pending |
| 07 — Quality | `fix/quality-and-testing` | CI, tests, Windows/manual checks, recovery | Merged — PR #7; 148 automated cases passed; live test pending |
| 08 — Submission | `docs/final-submission` | Real screenshots, README, oral checklist, Classroom | Documentation prepared; awaiting actual Windows evidence and submission |

## Priorities and dependencies
MVP before optional work: initialize → message/context Core → real Ollama adapter → usable UI → manual live test. Optional features only when core behavior and deadline are secure. Phase 04 must verify Ollama HTTP contract; Phase 05 must preserve UI responsiveness.

## Proposed compressed schedule (not a guaranteed delivery)
- **16 Dec:** Phase 01 planning, Phase 02 initialization, Phase 03 Core as time permits.
- **17 Dec:** Real Ollama integration and minimal UI.
- **18 Dec:** Testing, optional features only if feasible.
- **19 Dec:** Final README, verified screenshots and preparation.
- **20 Dec:** Professor's submission deadline.

## Exit gates
- 01: Requirements traced to handout, substantive docs, reviewable PR.
- 02: SDK/Windows CI restore/build, project references and smoke tests verified.
- 03: Ordered context and failure/clear/cancel tests actually pass.
- 04: Fake HTTP tests plus separate real Ollama/model smoke test.
- 05: Real WinForms send/receive, follow-up context and offline feedback on Windows.
- 06: Optional features tested or explicitly deferred.
- 07: Actual automated/manual evidence and privacy audit.
- 08: >=2 genuine screenshots, runnable setup README, student number, repo name resolved, GitHub/Classroom done.

## Scope control
One branch/PR per phase, no unapproved main modifications beyond initial bootstrap, no fabricated test claims. Progress status reflects evidence, not code presence alone.

## Phase 02 progress
PR #2 merged into main at `e388e0da901c42e7721de5afbef9bcf2e99a7ca9`. [Windows .NET CI run 49729407722](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49729407722) completed successfully. Manual Windows launch remains pending. Repository naming mismatch is resolved.

## Phase 03 progress
Core types, message validation, immutable ordered history and async request coordination are implemented; isolated tests cover context, validation, failure, cancellation, concurrency and clear. Phase 03 exit remains gated on actual CI success and PR review. Phase 04 implements the real Ollama adapter; the desktop shell remains unchanged.

## Phase 04 progress
PR #3 merged at `1369af19a53c63ba1c73fcc8415b6df85dd138b0`; [Windows CI run 49730180739](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49730180739) succeeded. Actual Ollama adapter, local transport and typed failure handling now exist, with HTTP-handler tests. Live Ollama is separately blocked by unavailable local runtime; Phase 05 will compose the adapter into WinForms. Do not claim the final chatbot works until the live and desktop checks pass.

## Phase 05 progress
PR #4 merged at `95bdb24a2cd72990af633935d1898bc1947b66c4`; [Windows CI run 49741470541](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49741470541) succeeded. Real service composition, native WinForms transcript/composer, pending status, cancellation, clear and error/retry state now implemented. App presentation-state tests authored. No Windows UI or real Ollama model available in this workspace; manual launch and live demo remain mandatory. Optional Phase 06 items should not delay mandatory verification.

## Phase 06 progress
PR #5 merged at `b25e0862d0640001d24d6a69e3def71768f37f55`; [Windows CI 49742524390](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49742524390) succeeded. Optional model discovery, settings and explicit one-slot persistence are implemented on Phase 06 branch with authored tests. Remaining phases prioritize final verification and submission. No live model, Windows GUI, student number or authentic screenshots have been supplied.

## Phase 07 progress
PR #6 merged and [Windows CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49743504187) succeeded (142 cases). Phase 07 adds bounded JSON, regression tests, opt-in real C# diagnostic and manual checklist. Phase 08 is gated on actual screenshots, student number, current CI and runtime evidence.

## Phase 08 preparation
PR #7 merged at `a8fdcfecd77aef641de65050f345230de0b295c5` and [main CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49745023956) passed all 148 tests. Final README, submission report and oral guide are prepared. Actual screenshot and runtime fields remain empty for local Windows validation; author name confirmed, student number omitted at author direction (instructor requirement unresolved). Final assignment not yet submitted.
