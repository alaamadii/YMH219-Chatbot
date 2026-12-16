# Conversation Context and State

## Core requirement
Retain conversation messages in an ordered collection and include previous turns in every subsequent request so the model can answer follow-ups. Merely showing history on screen without sending it to the model does **not** satisfy the assignment.

## Message model
- `ChatMessage`: `Role` (System, User, Assistant), `Content` (Unicode string), optional timestamp/ID for display or future persistence.
- `Conversation`: immutable snapshot with unique identifier, creation/update UTC and ordered committed messages. Title deferred.
- System instructions are optional and may be inserted as a separately labeled `system` message.
- Preserve order, distinguish roles, and do not trust content as code or application commands.

## Implemented send operation (Core) and planned UI behavior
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
Single active request per current conversation. The manager guards state with a short lock and per-request identity; it never holds the lock across an await. A second send while busy returns `Busy` without calling the provider. `Clear()` replaces the conversation and invalidates the old identity, allowing a fresh send. Old completion returns `Cancelled` even if the provider ignored cancellation, without touching new history/busy state. The future App owns `CancellationTokenSource` and must cancel it on clear/close (or model switch when resetting context): `Clear()` alone invalidates results but does not stop provider computation. The manager checks caller cancellation before invoking the service and again before committing; cancellation after a successful commit does not undo that turn.

## Acceptance tests
- One user message produces payload with just that user message plus optional system message.
- Two turns produce payload ordered `user, assistant, user`.
- Failed request does not append an invented assistant reply.
- Cancelled request leaves the manager in a recoverable state.
- Clear results in a clean context for next request.
- Arabic and Turkish Unicode preserved without encoding corruption.

## Privacy
Messages are kept in memory by default and sent to the configured provider only when Send is pressed. Save/load is optional; if enabled, store under per-user LocalAppData, not in repository, and provide deletion.

## Example of actual Core contract
For input `"first"` followed by `"follow up"`, a successful first response produces the next immutable request snapshot `[User("first"), Assistant(previous reply), User("follow up")]`. With a configured system message it is prepended exactly once per request. A failed second send leaves the original two messages untouched; retry constructs a fresh snapshot without duplicating the draft.

## Bounds and ownership
Reject blank or over-16,000-code-unit user messages before calling the service. All successfully committed turns are retained; there is no automatic history truncation or token accounting. The provider must report context-window rejection as a recoverable error. For the small educational MVP, immutable copies simplify safety and review; copying grows with history length. UI owns pending text, and no data is stored on disk. Optional settings and persistence are not implemented.

## Phase 05 presentation wiring
The App renders committed Core messages plus one pending user message while awaiting the real service. `ChatSession` prevents duplicate sends, keeps the draft read-only during work, and clears it only after a successful committed pair. Failed/cancelled turns remove pending display while preserving draft and previous committed history. Confirmed clear empties draft/history, invalidates Core identity and cancels the token. App waits for the old task to settle before enabling a new send. No file persistence.

## Phase 06 settings and restore
Optional settings changes start a new conversation after user confirmation; unchanged settings preserve it. Restore validates complete user/assistant pairs and replaces manager snapshot only while idle. System instruction is prepended once to each request, never stored among committed transcript pairs. No model request is made by loading or settings changes. Archive draft/pending data is excluded. Clear retains current settings and does not delete the saved copy.
