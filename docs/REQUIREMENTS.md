# Software Requirements Specification

## Authority and status
Based on the professor's three-page **LLM ile Sohbet Botu (Chatbot)** handout, dated by deadline **20.12.26**. The table describes intended final requirements. Implementation and verification status are recorded below. Distinguish **Required**, **Optional**, and **Engineering recommendation**.

## Functional requirements
| ID | Type | Description | Acceptance evidence |
|---|---|---|---|
| FR-01 | Required | User can enter and send a message | Real UI send action and visible user text |
| FR-02 | Required | Bot reply appears in chat UI | Actual response from selected LLM |
| FR-03 | Required | Conversation history stored in a collection | Ordered previous turns available in memory |
| FR-04 | Required | Previous context is sent with subsequent requests | Fake HTTP payload test showing full ordered history |
| FR-05 | Required | Supports a local tool such as Ollama or cloud API | Documented provider, operational live example |
| FR-06 | Required | Chat service isolated from UI | Dedicated service class, no HTTP/JSON parsing inside form |
| FR-07 | Required | HTTP POST with JSON request body | Fake HTTP request assertion |
| FR-08 | Required | Async/await; no UI blocking | Responsive window during slow request |
| FR-09 | Required | Serialize and deserialize JSON using System.Text.Json | Typed contract tests, actual response handling |
| FR-10 | Required | Service/network errors handled without crashes | Offline and malformed-response tests, user feedback |
| FR-11 | Required where cloud used | No embedded or committed API keys | Secret scan/code review |
| FR-12 | Required | Educational, lawful, non-abusive use | README guidance and scope |
| FR-13 | Optional | Custom system instructions / role | Configured role influences request payload |
| FR-14 | Optional | Save and load conversation to file | Restart restores opt-in chat |
| FR-15 | Optional | Select available model | Models discovered/selected accurately |
| FR-16 | Optional | Clear conversation command | History and UI reset together |
| FR-17 | Engineering | Validate blank or too-large messages | No requests sent for invalid messages |
| FR-18 | Engineering | Cancel pending request safely | Old answer cannot corrupt a newer chat |
| FR-19 | Engineering | Restore control state after failures | Retry possible without app restart |

## Non-functional and delivery requirements
| ID | Type | Requirement |
|---|---|---|
| NFR-01 | Required | C#/.NET application targeting Windows Forms and usable in Visual Studio |
| NFR-02 | Required | Readable object-oriented design, isolated service, error control |
| NFR-03 | Required | Include source files, ignore `bin/`, `obj/`, `.vs/` |
| NFR-04 | Required | README: project summary, technology/NuGet, setup/run instructions, core features, >=2 genuine screenshots, limitations, student full name and number |
| NFR-05 | Required | Meaningful commit history and publicly visible repository on GitHub |
| NFR-06 | Required | Link GitHub profile on Classroom; submit before **20 December 2026** |
| NFR-07 | Required | Brief oral explanation readiness |
| NFR-08 | Engineering | Tests must not require a live LLM service |
| NFR-09 | Engineering | No source text/credentials in diagnostic logs |
| NFR-10 | Engineering | Explicit, documented local provider and installed model prerequisite |

## Professor's scoring (100 points)
- 40 — Running application and required functions.
- 20 — Object-oriented design, code organization, error handling.
- 10 — User interaction and feedback.
- 15 — Git/GitHub meaningful commits and ignore rules.
- 10 — README, screenshots, run explanation.
- 5 — Explaining code during a short oral check.

## Acceptance cases (planned)
- TC-01: Send a message and display actual reply.
- TC-02: Submit second message: HTTP payload includes previous user/assistant messages in correct order.
- TC-03: Blank message prevented.
- TC-04: Ollama unreachable shows helpful feedback without closing.
- TC-05: Slow response does not freeze WinForms.
- TC-06: Invalid or missing JSON produces error.
- TC-07: HTTP 404 for absent model or wrong endpoint reported.
- TC-08: Cancellation does not append an invented assistant reply.
- TC-09: Unicode Turkish/Arabic exchange.
- TC-10: Optionally save, reload, clear messages.
- TC-11: README, screenshots, .gitignore, Git history and source verified.

## Submission caveat
The professor names **`YMH219-Chatbot`**, and the repository now uses that exact name.

## Phase 02 requirements status
NFR-01: C# and Windows Forms project structure now exists, but successful Windows compilation and launch require CI/manual verification. NFR-03: generated build directories were already ignored in Phase 01. FR-01 through FR-19 remain unimplemented, including real chat, context and API integration. No user-facing functionality is accepted based only on project scaffolding.

## Phase 03 traceability
| Requirement | Phase 03 evidence | Remaining |
|---|---|---|
| FR-03 | `Conversation.Messages` is an ordered read-only collection of committed message pairs | UI transcript |
| FR-04 | `ConversationManager` passes full previous context + pending message to `IChatService`; synthetic service test verifies roles/text | Actual HTTP JSON mapping and live follow-up |
| FR-06 | Core `IChatService` interface isolates provider from UI | Concrete Ollama service |
| FR-08 | Async manager awaits provider outside state lock | WinForms event handlers and responsiveness test |
| FR-10, FR-19 | Typed failures, intact history, retry and busy-state recovery | Adapter error categories and visible UI feedback |
| FR-13, FR-16 | Optional system instruction and clear/reset supported at Core boundary | UI controls are optional, not yet implemented |
| FR-17, FR-18 | Blank/oversized text and blank model guard, token forwarding, stale result rejection | UI cancellation wiring and provider cancellation |
| NFR-01, NFR-08 | Phase 02 Windows CI succeeded; Phase 03 adds independent synthetic tests | Phase 03 execution, GUI and live model verification |

All Phase 03 test claims are authored coverage until CI runs. No FR requiring actual UI/provider execution is marked accepted.

## Phase 04 traceability
| Requirement | Implementation evidence | Remaining |
|---|---|---|
| FR-04 | HTTP test asserts second POST includes first user and assistant, then pending user | Live follow-up |
| FR-05, FR-06 | Actual local Ollama endpoint and encapsulated `OllamaChatService` | Install model; live demo; App wiring |
| FR-07, FR-09 | POST, explicit wire DTOs, `System.Text.Json`, validated completed assistant result | CI and live model |
| FR-08, FR-18 | Async HTTP, linked deadline token through body, cancel/timeout tests | UI responsiveness and cancellation wiring |
| FR-10, FR-19 | Typed transport/status/invalid-response failures and retry test without duplicate context | Friendly UI and real offline demo |
| FR-11, NFR-09 | Loopback origin, protected transport, no key or raw logs | Review App configuration; disable cloud on local Ollama |
| NFR-08 | Synthetic HTTP handler tests, no model/runtime dependency | Phase 04 CI result |

Phase 03 CI passed. Phase 04 tests are authored coverage, not live API evidence.

## Phase 05 traceability
| Requirement | Code/automated evidence | Remaining verification |
|---|---|---|
| FR-01, FR-02 | MainForm input, Send, pending and committed transcript; real Ollama composition | Actual response on Windows |
| FR-03, FR-04 | Committed history rendered; previous adapter CI passed; session tests verify follow-up/retry | Live follow-up |
| FR-05–09 | Program wires actual local provider; Form async events; previous HTTP CI passed | Live endpoint and responsive UI |
| FR-10, FR-19 | Actionable ChatErrorText, preserved draft, status and recovery | Real offline/restart demo |
| FR-16–18 | Confirmed clear, input guard, caller cancellation and stale result rejection | Manual controls and closing |
| NFR-01, NFR-02, NFR-08 | Native WinForms and isolated App presentation tests | Phase 05 Windows CI, visual verification |
| NFR-04 | Updated run/user guide | Student number and at least two authentic screenshots |

Phase 04 CI succeeded. Phase 05 automated tests are authored; no manual acceptance case is marked passed yet.

## Phase 06 traceability
| Requirement | Code coverage | Remaining |
|---|---|---|
| FR-13 | System prompt setting; reset on change; role prepended to next request | Actual Windows/model demonstration |
| FR-14 | Validated versioned one-slot JSON save/load/delete, archive tests and App state | Actual Windows file operations, restart and restore |
| FR-15 | Real GET /api/tags discovery, selection restricted to reported/current tag, fake HTTP tests | Live installed list and selected model send |
| FR-16 | Existing confirmed clear; separate saved-copy deletion | Manual clear/restore evidence |
| FR-18, FR-19 | Utility busy/cancel, failed load preserves current state | Phase 06 Windows CI and manual verification |
| NFR-09, NFR-10 | Local unencrypted file warning, ignored slot filename, cloud model filtering and local-only setup instructions | Review actual machine privacy configuration |

No actual Windows/model acceptance is asserted.

## Phase 07 quality verification
Baseline NFR-08 build/test evidence: 142 automated tests passed ([Phase 06 Windows CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49743504187)). New provider body limits strengthen resource/error isolation without changing mandated full-context POST. The opt-in tool verifies real provider and Core; human Windows acceptance and submission requirements remain unresolved. See [quality report](QUALITY_REPORT.md) and [manual acceptance](MANUAL_ACCEPTANCE.md).

## Phase 08 final traceability
[Final submission report](FINAL_SUBMISSION.md) maps all instructor scoring categories to implemented code and verified evidence. NFR-01/08 automated build/test evidence: [merged main CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49745023956), 148 passed with zero build warnings/errors. NFR-03/05: public named repo with meaningful phased history and ignore rules; NFR-04: README and confirmed name prepared, genuine screenshots/number outstanding (number omitted at student direction). NFR-06 Classroom submission outstanding. NFR-07 oral study guide prepared. All live behavior and UI acceptance remain separate, including model answers, context and service-offline recovery.
