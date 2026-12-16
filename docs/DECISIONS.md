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
