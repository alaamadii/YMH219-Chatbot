# Software Architecture

> Original design recorded in Phase 01; the Phase 02 project scaffold is now present. Future chatbot functionality remains planned.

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

## Planned solution structure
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
- `OllamaModelService` (optional): `GET /api/tags`, accurately lists installed local models.
- `IConversationRepository` (optional): explicit persistence with opt-in save/load, safe JSON replacement and deletion.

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
Choose and document exactly when the user message is appended (before sending or after success). Recommended: show it as a pending UI message, persist it with the assistant turn on success; errors should preserve the typed text for retry and must not create duplicate user turns. Service receives a complete ordered snapshot. Implement/test this in Core.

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
