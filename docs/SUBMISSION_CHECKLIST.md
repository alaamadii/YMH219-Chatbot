# Final Submission Checklist — YMH219 Chatbot

## Final verification update — 16 December 2026

- [x] Local Windows Release build succeeded with three NU1900 advisory-service warnings; 148 automated tests passed.
- [x] Real local Ollama replies, context follow-up, offline draft/history preservation and successful retry observed.
- [x] Two genuine application screenshots saved in `screenshots/` and linked from README.
- [x] Author name in README: **ALAA K M MADI**. Student number intentionally omitted at the student's request.
- [ ] Strict warnings-as-errors build: NU1900 remains blocked by unreachable NuGet advisory service; check GitHub CI.
- [ ] Classroom submission, clean-clone second-machine test and unexecuted manual cases remain open.

## Required repository and GitHub
- [x] **Repository name matches handout:** `YMH219-Chatbot`.
- [x] A public repository exists.
- [ ] GitHub profile URL added to Google Classroom.
- [x] Source compiles on Windows; actual [merged main CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49745023956) passed.
- [x] Required chat, context and offline recovery operated in the actual Windows/LLM demo.
- [x] `.gitignore` excludes bin/, obj/, .vs/, generated artifacts, secrets and local chat data.
- [x] PRs #1–#7 merged in sequence, with progressive phase commits.
- [x] GitHub repository metadata confirms exact public repository name.
- [ ] Verify it is visible from the GitHub profile page before Classroom submission.
- [ ] Clean clone and attempt on another computer completed.

## Functional
- [ ] User can send message and see real bot answer.
- [x] Ordered conversation history retained in implementation and verified by synthetic tests; live follow-up remains pending.
- [x] Subsequent model request includes prior turns and context (automated HTTP payload assertions).
- [x] Async HTTP POST with System.Text.Json (implementation and automated tests).
- [x] Separate chat service class and independent Core contracts.
- [ ] Friendly server-offline and other error handling.
- [x] Local Ollama implementation requires no API key; no cloud provider adopted.
- [x] Educational/lawful use documented.

## README and screenshots
- [x] Project name and short description.
- [x] Tech/NuGet versions.
- [x] Installation/launch instructions with model prerequisites.
- [x] Implemented features and limitations.
- [x] At least 2 **genuine** screenshots from running Windows app.
- [x] Student name: ALAA K M MADI (confirmed by student).
- [ ] Student number: omitted at student direction; instructor requests it, so this criterion remains unresolved. Do not invent or publish without direction.
- [x] Screenshot files referenced by README.

## Verification and submission
- [x] Verified Phase 07 restore, Release build and 148 tests on PR and merged main; 0 warnings/errors.
- [x] Real Ollama model communication tested.
- [x] Context follow-up demonstrated.
- [x] Offline graceful recovery demonstrated.
- [x] [Oral exam guide](ORAL_EXAM_GUIDE.md) prepared (student must study and demonstrate).
- [ ] Final submission completed by **20.12.2026**.
- [ ] Classroom submission confirmation saved by student.

## Optional — not required for professor minimum
- [x] System role/prompt implemented; manual demonstration pending.
- [x] Save/load history implemented; manual demonstration pending.
- [x] Model selector implemented; manual demonstration pending.
- [x] Clear conversation implemented; manual demonstration pending.

No screenshots, model output, CI successes or classroom submission have been verified as of Phase 01.

## Phase 02 verification status
- [x] Five-project .NET 10/Windows Forms solution scaffold prepared.
- [x] Four architecture smoke test methods authored.
- [x] Windows CI workflow configured.
- [x] Phase 02 NuGet restore, Release build and automated tests passed on [Windows CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49729407722).
- [ ] Windows application launched and observed manually.
- [ ] Real model conversation, follow-up context, offline handling and screenshots (later phases).
These are implementation-preparation checks, not final-assignment completion evidence.

## Phase 03 verification status
- [x] Immutable role-based messages, ordered in-memory history and async service contract authored.
- [x] Core tests authored for validation, context, retry, cancellation and stale responses.
- [x] Phase 03 Windows CI passed and PR #3 merged ([run](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49730180739)).
- [ ] Actual model HTTP payload, WinForms transcript, user-visible errors, live demonstration and screenshots (later phases).
Do not check the final functional acceptance boxes until real provider and UI evidence exists.

## Phase 04 verification status
- [x] Real provider adapter and separate HTTP DTOs implemented.
- [x] HTTP-context, serialization and error/cancellation tests authored.
- [x] Local model setup, privacy configuration and manual API smoke-test documented.
- [x] Phase 04 Windows CI passed and PR #4 merged ([run](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49741470541)).
- [ ] Live local Ollama API test, C# desktop integration, actual responses, offline recovery and screenshots.
Do not treat synthetic fixtures or direct API runtime checks as evidence of a functioning desktop chatbot.

## Phase 05 verification status
- [x] Real provider wired into Windows Forms composition root.
- [x] Transcript, composer, status, pending message, cancellation, clear confirmation and retry authored.
- [x] App presentation-state tests authored and added to solution.
- [x] Phase 05 Windows CI passed and PR #5 merged ([run](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49742524390)).
- [ ] Actual Windows launch, real LLM reply and follow-up, offline recovery and UI accessibility/resize checks.
- [ ] Two genuine screenshots, student number and final submission evidence.
Final functional checks remain open until live evidence is observed.

## Phase 06 verification status
- [x] Optional model catalog, prompt settings, clear and explicit versioned archive features authored.
- [x] Synthetic automated cases for archive, model discovery and presentation state authored.
- [x] User-facing local plaintext storage warnings and ignore rules.
- [x] Phase 06 Windows CI passes and PR reviewed/merged ([run](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49743504187)).
- [ ] Real Windows optional features verified in addition to mandatory chat/context/error behavior.
- [ ] Authentic screenshots and student number received. No classroom submission performed.

## Phase 07 quality gate
- [x] Verified baseline: 142 passing automated cases, 0 build warnings/errors.
- [x] Response caps, regression coverage, strict CI and real diagnostic authored.
- [x] Phase 07 CI passed and PR #7 merged ([PR CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49744345343), [main CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49745023956)).
- [ ] [Manual acceptance](MANUAL_ACCEPTANCE.md) actually executed; live model, GUI, context and recovery evidence recorded.
- [ ] Student number and at least two authentic screenshots added in Phase 08.

## Phase 08 final preparation
- [x] Final README, author name, evidence report, Turkish oral explanation guide and screenshot capture instructions prepared.
- [ ] Phase 08 documentation PR checks pass and student merges PR.
- [ ] Complete [manual acceptance](MANUAL_ACCEPTANCE.md) locally and record evidence.
- [ ] Capture and add two actual screenshots and valid README references.
- [ ] Instructor student-number criterion resolved (not included at student request).
- [ ] Verify profile link, submit via Google Classroom and confirm delivery. See [final report](FINAL_SUBMISSION.md).
