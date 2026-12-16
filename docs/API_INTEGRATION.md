# Ollama API Integration — Phase 04

## Contract and sources
The real adapter implements Ollama's local non-streaming chat API. Official references reviewed on 16 December 2026:
- [Generate a chat message](https://docs.ollama.com/api/chat)
- [API errors](https://docs.ollama.com/api/errors)
- [API introduction](https://docs.ollama.com/api/introduction)
- [Local-only mode](https://docs.ollama.com/faq#how-do-i-disable-ollamas-cloud-features)

These describe the protocol; no live Ollama instance is installed or verified in the development workspace.

## Endpoint and request
`POST http://localhost:11434/api/chat`; Content-Type: application/json. Local downloaded models do not need an API key. The App should create a shared client using `OllamaHttpClientFactory.Create()` and select `OllamaOptions.DefaultModel` (`qwen2.5:1.5b`) unless configured otherwise.

Illustrative synthetic input:
```json
{
  "model": "qwen2.5:1.5b",
  "messages": [
    { "role": "system", "content": "You are a helpful study assistant." },
    { "role": "user", "content": "Explain encapsulation in C#." }
  ],
  "stream": false
}
```

The service converts every immutable Core message into a provider DTO with lowercase role and unmodified Unicode content. It does not trim or summarize prior history. The model name is trimmed. `JsonContent.Create` uses System.Text.Json; responses are parsed with `JsonSerializer.DeserializeAsync`. No streaming or tool execution is implemented.

## Response validation
Illustrative fixture only:
```json
{
  "message": { "role": "assistant", "content": "Example answer" },
  "done": true
}
```
A successful response must be valid JSON with `done: true`, exactly assistant role, nonblank content and no nonblank error. Unknown fields are ignored. A partial, empty or malformed response is rejected; no fabricated assistant message. Assistant text is displayed as data in the future App. Model output can still be incomplete or inaccurate; no token-window guarantee.

## Implementation
- `OllamaOptions`: immutable HTTP(S) loopback origin, default model constant and request deadline (3 minutes by default, positive and at most one hour).
- `OllamaHttpClientFactory`: reusable caller-owned HTTP client; redirects, proxies and cookies disabled. Its intrinsic timeout is infinite because the adapter owns the per-request deadline.
- `OllamaChatService : IChatService`: constructs POST request, awaits headers and body, maps response/error to Core result. Client is injected and never disposed by service; request, response, body and linked token source are disposed.
- Internal DTOs in `OllamaDtos.cs`: explicit JSON property names; no provider types in Core.
- The linked token combines caller cancellation and the request deadline, covering headers and body. Caller cancellation takes priority over timeout when both are signalled. No automatic retries.

## Failure mapping
| Outcome | Core category |
|---|---|
| Empty/invalid model, empty message list, last item not valid user message | Validation |
| Caller cancelled or HTTP 499 | Cancelled |
| Deadline / transport cancellation without caller cancellation / HTTP 408 or 504 | Timeout |
| HTTP/network or I/O failure | Unreachable |
| HTTP 404 with recognizable model-not-found JSON error | ModelNotFound |
| Other non-success status (including generic 404, 307, 429, 503) | ProviderRejected |
| Successful HTTP status but invalid JSON, missing completion, wrong role or empty answer | InvalidResponse |
| Unclassified exception | Unexpected |

The 404 check is intentionally conservative and not a guaranteed match for every Ollama version. Provider error text and response bodies are not returned or logged. Model-specific context errors may appear as ProviderRejected; the App should show recoverable guidance rather than silently dropping messages.

## Security boundary
Only loopback origins without credentials, path, query or fragment are accepted. The production factory disables automatic redirects and proxies; an arbitrary injected client is trusted and must not be used for production. Local endpoint does not itself guarantee offline operation: install the local model and disable Ollama cloud features (see `LLM_CONFIGURATION.md`). No cloud fallback, secrets, conversation logs, tool execution or remote endpoint UI.

## Verification
Deterministic HTTP-handler tests cover the real adapter and manager-to-HTTP context; they do not invoke Ollama. For live verification see `LLM_CONFIGURATION.md`. WinForms wiring and screenshots belong to Phase 05 and final verification.

## Phase 05 composition
`Program.Main` now creates one production client with `OllamaHttpClientFactory.Create()`, instantiates `OllamaChatService`, wraps it in Core `ConversationManager` and App `ChatSession`, and injects the session into `MainForm`. The App uses the fixed default model and local endpoint. Async close cancels active work before the client is normally disposed. Actual desktop/model behavior still requires manual verification.

## Phase 06 model discovery
`OllamaModelCatalog` calls official [GET /api/tags](https://docs.ollama.com/api/tags), checked during this phase, through the same loopback-only HttpClient. A successful response must have a models array with string name fields; names are filtered, deduplicated and sorted. Explicit remote metadata and obvious cloud suffixes are excluded, but tag discovery does not guarantee local-only inference or chat capability. Keep Ollama cloud disabled. A ten-second linked deadline covers headers and body. Empty list is a valid response, not invented models; transport, JSON, status and cancellation map to typed failure. Current model is retained if discovery fails. No model download or automatic send.

## Phase 07 response limits
Buffer at most 4 MiB on successful POST /api/chat, 1 MiB on GET /api/tags and 64 KiB when classifying 404. A declared over-limit size is rejected immediately; absent/misleading length is checked against actual bytes read. The reader stops at limit + one byte, passes the linked token and does not return partial JSON. Oversized successful responses map to InvalidResponse; oversized 404 maps to ProviderRejected. Other unsuccessful statuses still do not read provider bodies.
