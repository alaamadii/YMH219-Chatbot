# Windows Forms UI Design

> Planned screen and controls. No screenshots or implementation yet.

## Main form
- `MainForm`: title **YMH219 — AI Chatbot**, with minimum window size, resizable layout and status.
- `pnlConversation` (FlowLayoutPanel or scrollable RichTextBox): ordered role-labeled message bubbles/text, wraps long answers and Unicode.
- `txtMessage` (multiline TextBox): source message; keyboard Enter sends and Shift+Enter creates newline if implemented/documented.
- `btnSend`: validates and sends; disabled during in-flight request.
- `btnCancel`: cancels active request; visible/enabled only when waiting.
- `btnNewChat`: optional fresh conversation; should cancel/discard previous pending request.
- `btnClearHistory`: optional confirm and clear current conversation.
- `cmbModel`: optional installed-model selector; empty state when none.
- `lblConnectionStatus`: disconnected/connecting/ready/unknown without assuming server state.
- `lblStatus`: idle/sending/response/error/cancelled.
- `progressResponse`: indeterminate during response.
- `btnSettings`: optional configuration (system prompt, timeout).

## Layout
Use table layout/docking for resizable Windows Forms screen. Messages display on top, composer at bottom, model/status in top header. Prefer system font, accessible contrast, keyboard focus, text selectable/copyable. Handle right-to-left languages and Unicode without reversing code examples.

## UI state matrix
| State | Send | Cancel | Message | Status |
|---|---|---|---|---|
| Idle | Enabled for nonblank | Disabled | Editable | Ready |
| Validating | Disabled briefly | Disabled | Editable | Checking |
| Waiting | Disabled | Enabled | Preserved | Thinking... |
| Success | Enabled | Disabled | Cleared if committed | Ready |
| Failed | Enabled | Disabled | Preserved for retry | Friendly problem |
| Cancelled | Enabled | Disabled | Preserved for retry | Cancelled |

## Events
`btnSend_Click` awaits coordinator/service without `.Wait()`/`.Result`; `btnCancel_Click` signals token; `FormClosing` cancels; `txtMessage_TextChanged` updates send eligibility; `btnNewChat_Click` resets context atomically. Do not append assistant text on failed result. Always restore UI state in `finally`, and guard against stale answers after clear/close.

## Minimum demonstration
A real message appears in transcript, model response appears, a follow-up uses prior context, offline error remains readable, window stays responsive. No screenshot can be claimed until physically captured in working Windows UI.
