# Project Overview — YMH219 AI Chatbot

**Course:** Nesne Tabanlı Programlama (YMH 219)  
**Assignment title:** LLM ile Sohbet Botu (Chatbot) / Chatbot with LLMs  
**Deadline:** 20 December 2026  
**Specified repository name:** `YMH219-Chatbot`  
**Current repository:** `alaamadii/YMH219-Chatbot` (**matches the assignment sheet**).  
**Submission:** GitHub repository + Google Classroom.

## Educational goal
Develop a Windows Forms C#/.NET application that sends a user's message to a real large language model, displays its reply, and preserves conversational context by retaining the ordered message history. Encapsulate provider communication and conversation logic in a service class. Demonstrate asynchronous HTTP POST with a JSON request body, `System.Text.Json`, and recoverable failures.

## Required MVP
1. Enter and send a user message; receive and display a real model reply.
2. Keep messages in a collection and include relevant prior conversation in subsequent requests.
3. Connect to either a local LLM runtime or a cloud LLM API, documenting the provider.
4. Keep chat logic separate from the form in a service class.
5. Inform the user clearly when connection/service fails without crashing.
6. Supply buildable source, legitimate Git history, `.gitignore`, README with run guide and at least two actual screenshots.

## Chosen implementation approach (proposal)
Use **Ollama on localhost** and a small locally installed model, subject to available machine resources and live verification. The assignment allows cloud APIs too; no API key is needed for the proposed local default. Use .NET 10, WinForms, `HttpClient`, `System.Text.Json`, layered projects and xUnit. These are implementation decisions, not all instructor requirements.

## Optional scope
A configurable system prompt, model choice, clear-chat action, and saving/loading history to a local user-data JSON file. These must not block or delay the required chat and context behavior.

## Explicit non-goals
No cloud hosting, user accounts, enterprise agent tools, web search, paid inference, fine-tuning, real-time voice, or multi-user sync. Model response streaming may be added later only if required basic behavior is stable.

## Main acceptance walkthrough
With Ollama running and a model available: start the application, send a simple greeting, see a real reply; ask a follow-up referencing the first turn and confirm prior messages were supplied; stop Ollama and verify a visible error with intact chat and no process crash. Document environment, time, and observed outcome.

## Constraints
- Deadline is fixed by professor handout; the schedule is tight.
- Running Ollama and installing a model are external prerequisites and cannot be assumed.
- Local models can require substantial RAM/disk and may respond slowly.
- Actual functionality, screenshots, Git/CI results and oral readiness must be verified, not inferred from documentation.

## Phase 02 implementation boundary
The .NET 10 solution and minimal Windows Forms shell are scaffolded. An initial screen is not a real chatbot: conversation logic, Ollama connectivity and authentic screenshots remain future work. The repository was renamed to exactly match the instructor-specified name.

## Phase 03 implementation boundary
The Core layer now provides role-based immutable messages, in-memory conversation snapshots, validated async sending through `IChatService` and failure-safe state. The Phase 02 Windows CI passed. Real HTTP/model integration, WinForms chat controls and screenshots are still outstanding.

## Phase 04 implementation boundary
The actual Ollama adapter now POSTs ordered messages and parses completed replies through `IChatService`. Local transport and typed error handling are implemented. Phase 03 CI passed; Phase 04 automated tests and actual Ollama/WinForms verification remain separate.

## Phase 05 implementation boundary
Native WinForms interface and production composition now connect the actual local provider through Core. The App shows current transcript, pending input, status, progress, cancellation and clear; failed requests preserve drafts. Prior Windows CI passed but Phase 05 and actual live GUI are not yet verified.

## Phase 06 implementation boundary
Optional model selection, prompt customization and explicit local JSON history are implemented. The application remains educational, local-only by configuration, no automatic persistence, no server deployment. Prior CI passed; actual Windows and live model verification plus screenshots are still mandatory.
