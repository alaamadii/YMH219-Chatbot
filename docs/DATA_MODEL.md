# Data Model and Contracts

> Core contracts implemented in Phase 03; provider DTOs and optional persistence remain planned.

## MessageRole
Enum `MessageRole`: `System`, `User`, `Assistant`. Undefined roles are rejected by `ChatMessage`. Serialize to provider wire strings (`system`, `user`, `assistant`) only in Infrastructure.

## ChatMessage
Immutable sealed record `ChatMessage(MessageRole role, string content)` with get-only `Role` and `Content`; constructor rejects null, empty/whitespace content and undefined roles. Content is preserved exactly, including whitespace around nonblank text and Unicode. `ToString()` exposes only role and a redaction marker.

## Conversation
Immutable snapshot with `Id: Guid`, `CreatedAtUtc`, `UpdatedAtUtc` and `Messages: IReadOnlyList<ChatMessage>`. The internal append operation creates a new read-only collection with a complete user/assistant pair. Only `ConversationManager` owns mutation by replacing its current snapshot. Clear creates a new ID and timestamps; previously obtained snapshots remain unchanged. Title is deferred.

## ChatRequest
No separate request DTO is needed for this small application: `IChatService.SendAsync` receives the read-only ordered message collection, trimmed model name and cancellation token directly. The optional system message is first in the snapshot, not part of committed transcript. No remote endpoint or secret in Core.

## ChatResult / ChatError
`ChatResult.Success(ChatMessage)` requires assistant role; `ChatResult.Failure(ChatError)` requires a defined category. Get-only `IsSuccess`, `AssistantMessage` and `Error` express mutually exclusive success or failure. Categories: `Validation`, `Busy`, `Unreachable`, `Timeout`, `Cancelled`, `ModelNotFound`, `ProviderRejected`, `InvalidResponse`, `Unexpected`. Failure carries no assistant text or provider exception body. Real reply provenance is the responsibility of the future provider adapter; Core tests use only synthetic fixtures.

## ChatSettings
Configured model, timeout and local endpoint (Infrastructure/App configuration, not hardcoded Core domain). Optional system prompt. Never store cloud credentials with conversations.

## IChatService
`Task<ChatResult> SendAsync(IReadOnlyList<ChatMessage> messages, string model, CancellationToken cancellationToken)`. No WinForms or provider DTO types.

## IConversationRepository (optional)
Async load/save/delete contracts on versioned JSON envelope. Store in user-local data with explicit preference; corrupted or unsupported versions should not be silently overwritten. Clear should not silently delete unrelated conversations.

## Provider DTOs
Define `OllamaChatRequestDto`, `OllamaMessageDto`, `OllamaChatResponseDto` only in Infrastructure after verifying official schema. Use `System.Text.Json`. Do not bind domain records directly to provider schemas.

## Key invariants
- User and assistant turns must remain correctly ordered.
- Failed sends never create a fake assistant reply.
- Cancellation never causes stale response to append to another conversation.
- System messages are explicit and cannot be confused with user role.
- UTF-8/Unicode input works for Arabic, Turkish and English.

## ConversationManager and validation (Phase 03)
- Constructor: `ConversationManager(IChatService chatService, string? systemPrompt = null)`; a supplied prompt must be nonblank.
- `Current` returns the immutable committed `Conversation`; `IsBusy` describes the current conversation's active request.
- `SendAsync(string? content, string? model, CancellationToken cancellationToken = default)` validates, builds the request snapshot, awaits the service and commits a pair only upon valid success.
- `Clear()` creates a new empty conversation, invalidates outstanding results and retains the constructor's system instruction.
- `MessageValidator.MaxUserMessageLength` is 16,000 UTF-16 code units (an application input guard, not a model token limit). Nonblank model required, trimmed on send. No hardcoded model in Core.
- No UI, HTTP, JSON, storage or provider-specific packages are used. The service contract accepts cancellation; the App will own the cancellation token source and user-facing message mapping.

## Phase 04 actual provider DTOs
Internal `OllamaChatRequestDto` has explicit JSON keys `model`, `messages`, `stream`; each `OllamaMessageDto` maps `role` and `content`. `OllamaChatResponseDto` parses `message`, nullable `done` and optional `error`; missing completion remains distinguishable from true. `OllamaErrorDto` reads 404 error text only for classification. Nothing is logged or persisted. DTOs are Infrastructure-only; `ChatResult` still represents a single valid assistant message or typed failure.

## Phase 06 archive and model contracts
- `ConversationArchive(model, systemPrompt, messages)`: immutable copy of committed pairs; optional prompt max 4,000 UTF-16 code units. Archive's model tag is trimmed, nonblank, <=256 characters, no internal whitespace/control, obvious cloud suffixes excluded.
- `ConversationManager.CreateArchive(model)` and `Restore(archive)`: idle-only; restore gets new runtime identity and adopts settings/history atomically.
- `IConversationStore`: explicit async save/load/delete methods; no implicit storage.
- `IModelCatalog.ListAsync`: read-only sorted distinct supported names or typed error; empty successful list distinct from failure.
- Version 1 JSON archive schema: see [CONVERSATION_STORAGE.md](CONVERSATION_STORAGE.md); size limit 4 MiB. Invalid data never mutates current conversation.
