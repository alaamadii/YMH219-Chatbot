# Error Handling Contract

| Error | Detection | User-facing behavior | Recovery |
|---|---|---|---|
| Blank input | MessageValidator | Please enter a message | Edit and resend |
| No model selected | Configuration validation | Select/install model | Choose model |
| Ollama not running | `HttpRequestException` / refused connection | Cannot reach local Ollama | Start Ollama |
| Wrong endpoint | HTTP 404 or URI mismatch | Service/model not found | Check URL |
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
