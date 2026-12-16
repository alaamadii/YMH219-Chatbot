# Software Architecture

> Phase 05 implements the actual Windows Forms presentation and composition on the merged Phase 04 adapter.

## Overview
Small layered design: a WinForms presentation project, an independent domain/application project, and a provider/persistence implementation project. Dependencies point toward Core. Keep classes understandable to a YMH219 student.

```mermaid
flowchart TD
  UI["Chatbot.App / WinForms"] --> CORE["Chatbot.Core / interfaces, models, context"]
  UI --> INFRA["Chatbot.Infrastructure / API and persistence"]
  INFRA --> CORE
  INFRA --> OLLAMA["Ollama local HTTP API"]
  INFRA -. optional .-> FILE["Per-user JSON file"]
  CORETEST["Chatbot.Core.Tests"] --> CORE
  INFRATEST["Chatbot.Infrastructure.Tests"] --> INFRA
```

## Solution structure
- `src/Chatbot.App` — Windows Forms, `net10.0-windows`: Form and controls, error/status feedback, composition root, cancellation.
- `src/Chatbot.Core` — `net10.0`: `ChatMessage`, `Conversation`, `MessageRole`, `ChatResult`, `IChatService`, `ConversationManager`, input rules.
- `src/Chatbot.Infrastructure` — `net10.0`: `OllamaChatService`, request/response DTOs, reusable injected `HttpClient`, optional file repository.
- `tests/Chatbot.Core.Tests` and `tests/Chatbot.Infrastructure.Tests` — `net10.0`, xUnit; fake HTTP; no live model in CI.
- Root: `Chatbot.slnx`, `global.json`, `Directory.Build.props`, CI and documentation.

## Responsibilities
- `MainForm`: observe input, render ordered messages, invoke application services asynchronously, manage cancel/close, error feedback. No HTTP body construction.
- `ConversationManager`: maintains messages in order, validates user requests, snapshots history, appends the assistant's reply only when successful; prevents late responses corrupting conversation state.
- `IChatService`: `Task<ChatResult> SendAsync(IReadOnlyList<ChatMessage> messages, string model, CancellationToken token)`.
- `OllamaChatService`: serializes a snapshot into a JSON `POST /api/chat`, handles HTTP/timeout/errors, parses response and validates assistant text.
- `OllamaModelCatalog` via `IModelCatalog` (optional): `GET /api/tags`, accurately lists installed local models.
- `IConversationStore` / `JsonConversationStore` (optional): explicit persistence with opt-in save/load, safe JSON replacement and deletion.

## Sequence of one message
```mermaid
sequenceDiagram
  actor User
  participant Form as MainForm
  participant Manager as ConversationManager
  participant Service as IChatService/OllamaChatService
  participant LLM as Ollama
  User->>Form: Type and send
  Form->>Manager: Prepare message + previous context
  Manager->>Service: SendAsync(history snapshot + new message)
  Service->>LLM: HTTP POST JSON, stream=false
  LLM-->>Service: JSON with assistant reply
  Service-->>Manager: ChatResult
  Manager->>Manager: Append user and assistant on success
  Manager-->>Form: New visible state or friendly error
  Form-->>User: Reply, status, ready for next turn
```

## Conversation lifecycle
```mermaid
stateDiagram-v2
  [*] --> Idle
  Idle --> Validating: Send
  Validating --> Idle: Invalid input
  Validating --> Waiting: Valid
  Waiting --> Success: Real reply
  Waiting --> Error: HTTP/service issue
  Waiting --> Cancelled: User cancel
  Success --> Idle
  Error --> Idle
  Cancelled --> Idle
```

## Consistency rule
Implemented: only commit user and assistant together after a valid successful service result. The UI shows the draft as pending and preserves it on error. The service receives an immutable ordered snapshot. Core handles cancellation, busy requests and stale results after clearing; no provider or UI dependencies.

## Failure and privacy boundaries
Use cancellation, a finite timeout appropriate to slow local inference, friendly error categories (unreachable, missing model, timeout, bad JSON, cancellation), no fake success. No secret or raw chat logs in code or CI. Chat content is sent to configured endpoint only after a user clicks Send; default should be loopback.

## Alternatives
A single WinForms project reduces files but harms independent tests and encapsulation. Heavy dependency injection, event bus or database unnecessary for course. Streaming optional only after basic non-streaming API reliably works.

## Phase 02 implemented solution
- `Chatbot.slnx` lists five projects.
- `Chatbot.App` uses `net10.0-windows` and `UseWindowsForms`; references Core and Infrastructure.
- `Chatbot.Core` uses `net10.0` with only an assembly marker at initialization; no UI or provider dependency.
- `Chatbot.Infrastructure` uses `net10.0`, references Core, and currently has only an assembly marker.
- `Chatbot.Core.Tests` and `Chatbot.Infrastructure.Tests` use xUnit and reference their respective library.
- `Program.cs` calls `ApplicationConfiguration.Initialize()` then runs `MainForm`; designer contains an explanatory initialization screen. No chat functionality, context or Ollama HTTP code yet.
- Windows CI restores, builds in Release and runs tests. Actual success is not established until GitHub Actions completes.

```mermaid
flowchart TD
  APP[Chatbot.App WinForms] --> CORE[Chatbot.Core]
  APP --> INFRA[Chatbot.Infrastructure]
  INFRA --> CORE
  CT[Chatbot.Core.Tests] --> CORE
  IT[Chatbot.Infrastructure.Tests] --> INFRA
```

## Architecture gate
The Core assembly must never reference WinForms or Infrastructure, and Infrastructure must never reference App. Current smoke tests inspect assembly references, which supplement but do not replace project reference review.

## Phase 03 implemented Core
```mermaid
flowchart LR
  Caller["Future WinForms caller"] --> M["ConversationManager"]
  M --> V["MessageValidator"]
  M --> C["Conversation snapshot"]
  C --> CM["ChatMessage / MessageRole"]
  M --> S["IChatService"]
  S --> R["ChatResult / ChatError"]
  Adapter["OllamaChatService"] -. implements .-> S
```
The manager is an asynchronous orchestration class, not an HTTP client. It snapshots and updates state under a lock but awaits provider I/O outside the lock. Read-only collections contain immutable messages. A request identity prevents old completions from affecting a reset conversation. The App must cancel provider I/O when clearing/closing and guard its own UI lifecycle. Provider exceptions that escape classification are sanitized to `Unexpected`; no raw message or exception is logged. Core domain is covered by independent synthetic-service tests. Architecture smoke tests remain unchanged.

## Phase 04 implemented Infrastructure
```mermaid
flowchart LR
  CM["ConversationManager"] --> I["IChatService"]
  O["OllamaChatService"] -. implements .-> I
  O --> OPT["OllamaOptions"]
  O --> DTO["Internal wire DTOs"]
  O --> HC["Injected HttpClient"]
  HC --> L["Local Ollama /api/chat"]
  O --> R["ChatResult"]
```
Infrastructure owns the mapping from domain roles to wire strings and from HTTP/JSON outcomes to typed results. The adapter is stateless with respect to conversation history; each request uses the snapshot supplied by Core. The composition root in Phase 05 must create one reusable client with `OllamaHttpClientFactory.Create()`, inject it into `OllamaChatService`, and pass that service to `ConversationManager`. Dispose the client when the application shuts down after cancelling active I/O. No new package or UI change. See [API contract](API_INTEGRATION.md).

## Phase 05 implemented App
```mermaid
flowchart LR
  P["Program composition"] --> F["MainForm"]
  F --> S["ChatSession"]
  S --> M["ConversationManager"]
  M --> I["IChatService"]
  O["OllamaChatService"] -. implements .-> I
  P --> O
  P --> C["Reusable HttpClient"]
  O --> C
  C --> L["Local Ollama"]
```
`ChatSession` has UI-thread-owned presentation state and cancellation token lifetime, while `ConversationManager` owns immutable committed history. `MainForm` renders the transcript/pending draft, input controls and status, handles keyboard/mouse events and confirm-clear/close behavior. `ChatErrorText` maps typed errors to actionable messages. `Program` owns transport and form lifetime. No HTTP or JSON in UI; no test-service composition in production. A sixth project (`Chatbot.App.Tests`, net10.0-windows) tests the session state without constructing WinForms controls.

## Phase 06 optional features
`ConversationArchive` validates model, system prompt and immutable committed pairs; manager exports/restores archives only while idle. `IConversationStore` is implemented by Infrastructure's `JsonConversationStore`. `IModelCatalog` is implemented by `OllamaModelCatalog` using the shared production HTTP client. App's `ChatSession.Options.cs` coordinates archive/catalog operations and settings; SettingsDialog only edits displayed values. MainForm exposes explicit confirmable actions via Options; no storage/HTTP parsing in the form. Compose store/catalog in Program. Busy file/catalog operations share session cancellation, cannot overlap Send or Clear. See [storage](CONVERSATION_STORAGE.md).

## Phase 07 verification boundary
Infrastructure's internal BoundedJsonBody reads capped byte arrays using the existing linked request token; JSON parsing stays in Infrastructure. The separate net10.0 Chatbot.LiveCheck console project depends only on Core and Infrastructure and composes their real services. It is built in CI, never automatically executed. The desktop architecture is unchanged.

## Final review
Seven solution projects: three production layers, three automated test projects and one opt-in diagnostic. The composition root creates shared client, Core manager, catalog/store and form/session. Infrastructure is accessed through domain contracts; no new architecture changes in Phase 08. See [oral guide](ORAL_EXAM_GUIDE.md) for the implementation walkthrough.
