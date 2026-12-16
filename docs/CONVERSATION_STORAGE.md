# Conversation Storage — Phase 06

## Intent and privacy
History is in memory by default. `JsonConversationStore` implements `IConversationStore` for exactly one explicit local slot at `%LocalAppData%/YMH219-Chatbot/conversation.json`. No automatic saving, loading, server transmission or project-folder writes. The directory is injectable only for synthetic tests. The user must confirm saving, overwriting, loading and deletion. The file is plain, unencrypted JSON; avoid sensitive prompts. File removal is ordinary deletion, not secure erasure. Clear only resets the current chat.

## Schema version 1
Example synthetic format:
```json
{
  "version": 1,
  "model": "qwen2.5:1.5b",
  "systemPrompt": "Study assistant",
  "messages": [
    { "role": "user", "content": "Example question" },
    { "role": "assistant", "content": "Example answer" }
  ]
}
```
`ConversationArchive` copies and validates ordered complete user/assistant pairs, nonblank content, user message limit and supported model tag, with optional system instruction limited to 4,000 UTF-16 code units. System role is stored separately, not repeated in message pairs. A loaded archive receives a fresh runtime conversation ID/timestamps. No pending user message or unsubmitted draft is saved. No credentials or API endpoint is persisted.

## Save
Save is enabled for idle sessions with committed turns. The archive is validated, encoded using System.Text.Json and limited to 4 MiB (both input-size guard and encoded file cap). Write to a uniquely named temporary file in the same directory using asynchronous I/O, flush, then replace the saved slot only after writing completes. Cancellation before the final move leaves the previous copy intact. A completed move cannot be undone by late cancellation. Temporary cleanup is best-effort; full durability on power loss is not promised.

## Load
Read is bounded to 4 MiB. Unsupported version, missing data, invalid JSON, invalid roles, incomplete pairs and invalid settings are rejected. Validation finishes before changing Core state. If loading succeeds, restore the archived model/prompt/committed messages while idle and clear the draft. No LLM call occurs during restore. A saved model may no longer be installed; review current settings and use the downloaded model/cloud-disabled server before Send. The next actual send includes the restored system prompt once and all restored prior pairs.

## Delete
Deletes only the fixed slot, even when no copy exists. It leaves current in-memory chat and other files intact. Clear does not delete the saved slot. Copying JSON elsewhere or syncing/backing up the user's local folder is outside the app's control.

## Error handling and tests
File missing, inaccessible, invalid, oversized, or cancellation have sanitized status feedback; failed load preserves current conversation. Busy operations disable Send, Clear, settings and concurrent file work. Cancellation/close signals the operation token. Temporary-directory tests cover synthetic round-trip, replacement, cancelled save, invalid/oversized input and delete isolation; Core and App tests cover validation, restore context and state. No real user archives are committed.
