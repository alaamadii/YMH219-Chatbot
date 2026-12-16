# Windows Forms UI — Phase 05

## Actual screen structure
`MainForm` is a single, resizable Windows Forms screen. Layout uses native TableLayoutPanel/Panel controls, Segoe UI, dark text, white transcript/composer, muted status and blue primary action. Default client area 980×680; minimum window 690×520. The UI is an original layout, not a copy of another product.

| Component | Behavior |
|---|---|
| Header | App title, current model, localhost endpoint and default/custom prompt indicator (not an online indicator) |
| `transcript` | Read-only selectable RichTextBox, role-labeled text, scrolling, Unicode and word wrap |
| `txtMessage` | Multiline draft, 16,000 UTF-16 code-unit restriction, visible character counter |
| `btnSend` | Send valid draft only; Enter also sends, Shift+Enter inserts newline |
| `btnCancel` | Request cancellation only when a request is active |
| `btnClear` | Confirmation before clearing committed messages and current draft; cancels pending work |
| `lblStatus` | Friendly status/error guidance, color plus actual text |
| `progressResponse` | Marquee progress while request is pending, including cancellation unwind |

Users can select/copy transcript text; URLs in the transcript are not clickable and model text is never executed. Controls have accessible names and normal keyboard navigation. Manual testing must verify DPI scaling, focus, Arabic/Turkish rendering and wrapping; no claim of full bidirectional layout support.

## Composition and presentation state
`Program.Main` creates the caller-owned reusable client, default options, actual OllamaChatService, ConversationManager and ChatSession, then injects the session into MainForm. The parameterless form constructor is for designer use; the runtime always uses the composed session.

`ChatSession` is UI-thread-owned state, independently testable without mounting controls or calling a real model. It exposes committed messages, draft, pending text, status, busy/closing and allowed actions. It awaits the manager and never constructs HTTP/JSON. Presentation errors are mapped through ChatErrorText; raw provider text is not exposed. The Form is responsible for rendering controls and confirmation dialogs.

## State transitions
| State | Send | Cancel | Draft | Transcript |
|---|---|---|---|---|
| Idle / successful | Enabled for valid draft | Disabled | Editable | Committed history only |
| Waiting | Disabled | Enabled | Read-only, retained | Pending user entry + previous committed turns |
| Cancelling | Disabled | Disabled | Read-only until settled | Pending entry while waiting |
| Failure/cancelled | Enabled for valid preserved draft | Disabled | Editable | Previous committed turns only |
| Cleared while waiting | Disabled until old request settles | Disabled | Empty | Empty conversation |
| Closing | Disabled | Disabled | Read-only | No new actions |

On success, Core commits the user and assistant atomically, the UI renders the committed pair and clears the draft. On failure/cancel, the pending entry disappears, original draft remains editable for retry. Clear first invalidates Core identity and then cancels provider token; a new send waits for the old App task to settle. This avoids overlapping requests in the desktop UI even though the Core supports a fresh context after clear.

## Form lifecycle
Click/Enter event handlers await asynchronously; no `.Wait()` or `.Result`. The UI renders after starting the task and when it finishes. Normal close cancels in-flight work and defers closing until it completes, so the composition root disposes the client safely. Windows shutdown/task-manager close is not blocked. Old UI results do not update disposed controls. A late cancellation after Core already committed does not undo a completed reply.

## Scope and verification
No markdown rendering, streaming, automatic persistence or cloud connection. Phase 06 adds the optional settings and local archive actions below. Presentation-state tests use synthetic service fixtures, not WinForms control automation. The actual layout, Windows behavior, real model responses and two genuine screenshots must be verified on Windows.

## Phase 06 Options menu
- Model and system prompt: asynchronously fetch model names, show modal drop-down with actual reported tags plus current model marked unverified if absent; prompt textbox limited to 4,000 units. No changed settings without Apply and, if needed, confirmation that old conversation/draft will be discarded.
- Save local copy: requires committed history, explicit overwrite/privacy confirmation.
- Load saved copy: confirms replacement of current conversation, draft and settings; validates before applying.
- Delete saved copy: explicit confirmation, current chat unchanged.
- While any file/catalog operation is active, disable conflicting actions, allow Cancel and defer normal close until completion. Status feedback shows outcome; no fabricated model list or hidden persistence. Need actual DPI/layout and keyboard verification on Windows.
