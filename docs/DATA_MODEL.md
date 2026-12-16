# Data Model and Contracts

> Proposed contracts, not implemented in Phase 01.

## MessageRole
Enum or validated string: `System`, `User`, `Assistant`. Serialize to provider wire strings (`system`, `user`, `assistant`) only in Infrastructure.

## ChatMessage
Immutable record `ChatMessage(MessageRole Role, string Content)` with nonempty content validation. Do not log or include full text in `ToString()` if that exposes private inputs.

## Conversation
Holds `Id: Guid`, `CreatedAtUtc: DateTimeOffset`, `UpdatedAtUtc`, ordered `List<ChatMessage>`, optional `Title`. Expose read-only snapshot; avoid allowing UI to mutate history directly.

## ChatRequest
A snapshot containing model name, ordered message collection and optional system instruction; cancellation token passed separately to service. No remote endpoint or secret in Core.

## ChatResult / ChatError
Successful result holds a real nonempty assistant message; failure returns typed category: `Validation`, `Unreachable`, `Timeout`, `Cancelled`, `ModelNotFound`, `ProviderRejected`, `InvalidResponse`, `Unexpected`. Do not attach plausible fabricated replies to failures.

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
