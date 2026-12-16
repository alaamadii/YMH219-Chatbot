# Conversation Context and State

## Core requirement
Retain conversation messages in an ordered collection and include previous turns in every subsequent request so the model can answer follow-ups. Merely showing history on screen without sending it to the model does **not** satisfy the assignment.

## Message model
- `ChatMessage`: `Role` (System, User, Assistant), `Content` (Unicode string), optional timestamp/ID for display or future persistence.
- `Conversation`: unique identifier, creation/update UTC, ordered messages, optional title.
- System instructions are optional and may be inserted as a separately labeled `system` message.
- Preserve order, distinguish roles, and do not trust content as code or application commands.

## Proposed send operation
1. Snapshot currently committed history and validate new user text.
2. Build `context = [optional system message, history..., new user message]`.
3. UI shows pending user message, disables conflicting Send, allows Cancel.
4. Call service with immutable snapshot. The service must receive **all required prior turns**, not just latest text.
5. On success: commit new user message + real assistant response in order.
6. On failure: show recoverable message, preserve typed user input or pending draft for retry; do not commit assistant content or create duplicated history.
7. If cancelled or chat switched: old result must not update current chat.

## History limit decision
For MVP, retain all turns for short classroom demonstrations. For long conversations, warn of context/token/model limits or apply a transparent user-visible policy; never silently drop past messages while claiming complete memory. Exact token budgeting is provider/model dependent, deferred.

## Race conditions
Single active request per conversation for MVP. Use `CancellationTokenSource`; cancel on close and when chat is cleared. Use a generation ID or object identity so stale results are discarded after chat reset or switch.

## Acceptance tests
- One user message produces payload with just that user message plus optional system message.
- Two turns produce payload ordered `user, assistant, user`.
- Failed request does not append an invented assistant reply.
- Cancelled request leaves the manager in a recoverable state.
- Clear results in a clean context for next request.
- Arabic and Turkish Unicode preserved without encoding corruption.

## Privacy
Messages are kept in memory by default and sent to the configured provider only when Send is pressed. Save/load is optional; if enabled, store under per-user LocalAppData, not in repository, and provide deletion.
