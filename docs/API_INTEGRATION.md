# LLM API Integration Contract

> The API is not implemented in Phase 01. Verify installed Ollama version and its official HTTP API documentation before Phase 04.

## Planned local endpoint
Default Ollama base URL: `http://localhost:11434` (loopback, no cloud account).

Chat:
`POST /api/chat`

Illustrative request body:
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
This is a design fixture, not a claim of verified live output.

Illustrative response shape:
```json
{
  "message": { "role": "assistant", "content": "Example answer" },
  "done": true
}
```

## HTTP contract
1. Validate text and model configuration before creating a request.
2. Snapshot ordered message history, including prior user/assistant turns.
3. Use `HttpClient` injected into `OllamaChatService`; reuse across requests.
4. Serialize typed DTOs with `System.Text.Json`; POST JSON asynchronously.
5. Start with `stream=false`, since streaming responses require NDJSON parsing and extra state logic.
6. Validate HTTP status and response `message.role` and nonempty `message.content`; do not accept arbitrary JSON as a reply.
7. Distinguish user cancellation from timeout and network failure.
8. Do not dump request URI/body or model output to logs.
9. Use `CancellationToken` for all I/O. Do not block the UI thread.

## Failure cases
| Scenario | User-facing category | Response |
|---|---|---|
| Ollama stopped/connection refused | Unreachable | Start Ollama and retry |
| Model missing / 404 | Model unavailable | Install or choose a model |
| Bad endpoint / HTTP 4xx | Misconfiguration | Verify settings |
| HTTP 5xx | Provider failure | Retry or inspect Ollama |
| Invalid JSON or empty assistant reply | Invalid response | Retry; inspect compatible API |
| Request time exceeds configured time | Timeout | Retry or select smaller model |
| User cancels | Cancelled | Keep conversation usable |
| No installed models | Setup incomplete | Provide model installation instructions |

## Manual smoke-test gate
- `ollama --version`, `ollama list`, actual model present.
- POST a safe non-sensitive message; observe and document actual output.
- Send second turn and confirm payload includes prior user and assistant turns.
- Stop local server and confirm recoverable error.
- Record OS, Ollama version/model, tested date; no personal chat content in evidence.

## Security
Use loopback-only default. Reject/confirm user changes to remote endpoint rather than silently sending messages to third-party servers. No keys embedded in source. Avoid full request logging because payload contains user text.

## Provider references (to verify during implementation)
- https://docs.ollama.com/api/chat
- https://docs.ollama.com/api/tags
- https://ollama.com/library/qwen2.5
