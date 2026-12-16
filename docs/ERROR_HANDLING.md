# Error Handling Contract

| Error | Detection | User-facing behavior | Recovery |
|---|---|---|---|
| Blank or oversized input | MessageValidator | Enter 1–16,000 UTF-16 code units of nonblank text | Edit and resend |
| Concurrent send | Core manager returns Busy | Wait for current response | Retry after completion |
| No model selected | Configuration validation | Select/install model | Choose model |
| Ollama not running | `HttpRequestException` / refused connection | Cannot reach local Ollama | Start Ollama |
| Wrong endpoint | Generic HTTP 404 / rejected origin | Provider rejected request | Check local URL |
| Missing model | HTTP 404 and provider body | Selected model unavailable | Install/select model |
| HTTP 429 | Response status | Too many requests | Wait; no automatic spam retries |
| HTTP 5xx | Response status | Model service unavailable | Retry later |
| Timeout | Explicit timeout vs user cancellation | Response timed out | Increase timeout or use smaller model |
| Cancel | User `CancellationToken` | Request cancelled | Resend without corrupting history |
| Invalid/missing JSON | JsonException and DTO validation | Invalid model response | Inspect Ollama version |
| Empty assistant response | DTO validation | Model did not return valid answer | Retry |
| Unexpected error | Generic guarded boundary | Could not complete request | Try again; log safe metadata only |
| History corruption (optional) | File JSON schema validation | Saved history cannot load safely | Preserve file; allow manual recovery |

## Invariants
No crashes for recoverable errors, no fabricated replies, no secret or message exposure in stack traces, no UI blocking with `.Wait()`/`.Result`. Pending user input remains available after failures; user/assistant turns are committed only on success.

## Async lifecycle
A single active request per conversation; cancel on close, switch or clear. Use `try/finally` to reset UI controls and request generation guard to ignore stale responses. Distinguish caller cancellation from timeouts; do not show timeout when user clicked Cancel.

## Test design
Inject fake `HttpMessageHandler` and `CancellationToken`; simulate each exception and HTTP status deterministically. A real offline Windows demo is a separate manual test.

## Phase 03 implementation boundary
`ChatError` is the provider-independent failure category. `ChatResult` cannot contain both an error and an assistant message. Core returns `Validation` before provider invocation for invalid input/model, `Busy` for duplicate in-flight sends, `Cancelled` for caller cancellation or invalidated requests and `InvalidResponse` for a null provider result. An unclassified exception is converted to `Unexpected` without exposing exception text. Known provider/network/timeout categories will be classified by the Phase 04 adapter; user-visible strings and draft recovery belong to Phase 05.

## Phase 04 mapping
The actual adapter returns `Unreachable` for HTTP transport or I/O failure, `Timeout` for its deadline or HTTP 408/504, `Cancelled` for caller cancellation or HTTP 499, `ModelNotFound` only for recognized model-related 404 diagnostics, and `ProviderRejected` for other non-success statuses (no retries). A 2xx body must be valid completed assistant JSON or results in `InvalidResponse`. Unclassified exceptions map to `Unexpected`. Caller cancellation takes precedence if simultaneously signalled with deadline. Error content is not exposed; Phase 05 must map categories into friendly text. Full mapping and known limitations: [API_INTEGRATION.md](API_INTEGRATION.md).

## Phase 05 visible feedback
`ChatErrorText.For` maps every typed error to clear retry guidance without raw provider text. `ChatSession` preserves the draft on a failed/cancelled send, removes pending display and re-enables Send once the request settles; success clears the draft and shows the committed response. Cancel and clear do not fabricate an assistant turn. UI uses status text plus colors and marquee activity; no assumed online indicator.

## Phase 06 options errors
Model catalog failure leaves current model configured, not verified; no invented choices. Empty catalog is valid. Busy utility operations block overlapping Send/Clear. Archive failures (missing, invalid/oversize, access denied, I/O, cancellation) yield sanitized status. Invalid or cancelled load does not erase current history/draft; completed save/delete is not undone by late cancellation.
