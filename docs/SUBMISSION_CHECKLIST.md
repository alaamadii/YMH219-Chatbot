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
- [ ] Source compiles on Windows and required features operate.
- [x] `.gitignore` excludes bin/, obj/, .vs/, generated artifacts, secrets and local chat data.
- [ ] Commit history reflects progressive work rather than one last-minute upload.
- [ ] Repository visible in GitHub profile and link verified.
- [ ] Clean clone and attempt on another computer completed.

## Functional
- [ ] User can send message and see real bot answer.
- [ ] Ordered conversation history retained.
- [ ] Subsequent model request includes prior turns and context.
- [ ] Async HTTP POST with System.Text.Json.
- [ ] Separate chat service class, maintainable OOP.
- [ ] Friendly server-offline and other error handling.
- [ ] No API key committed if cloud provider adopted.
- [ ] Educational/lawful use.

## README and screenshots
- [ ] Project name and short description.
- [ ] Tech/NuGet versions.
- [ ] Installation/launch with model prerequisites.
- [ ] Implemented features and limitations.
- [ ] At least 2 **genuine** screenshots from running Windows app.
- [ ] Student name: Alaa Madi (verify display spelling).
- [ ] Student number supplied by student — **unknown, never invent**.
- [ ] Screenshot files referenced by README.

## Verification and submission
- [ ] Restore, Release build and tests pass (record actual results).
- [ ] Real Ollama model communication tested.
- [ ] Context follow-up demonstrated.
- [ ] Offline graceful recovery demonstrated.
- [ ] Oral explanation prepared (service class, POST JSON, async, history collection).
- [ ] Final submission completed by **20.12.2026**.
- [ ] Classroom submission confirmation saved by student.

## Optional — not required for professor minimum
- [ ] System role/prompt.
- [ ] Save/load history.
- [ ] Model selector.
- [ ] Clear conversation.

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
- [ ] Phase 07 CI passes and PR reviewed/merged.
- [ ] [Manual acceptance](MANUAL_ACCEPTANCE.md) actually executed; live model, GUI, context and recovery evidence recorded.
- [ ] Student number and at least two authentic screenshots added in Phase 08.
