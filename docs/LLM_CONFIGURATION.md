# Ollama Setup and Configuration

## Selected default
Local Ollama on Windows with a downloaded `qwen2.5:1.5b` model. The official [model tag](https://ollama.com/library/qwen2.5:1.5b) is available; actual storage, RAM, speed and installed version on the student's computer still need measurement. Repository does not install Ollama or download models.

## Windows setup
1. Download and install [Ollama for Windows](https://ollama.com/download/windows).
2. For local-only mode, set the Ollama user environment variable `OLLAMA_NO_CLOUD=1` and restart the Ollama application/server (or set `disable_ollama_cloud: true` in its server configuration; see [official FAQ](https://docs.ollama.com/faq#how-do-i-disable-ollamas-cloud-features)). Verify logs indicate cloud disabled. An environment variable set in a terminal does not affect an already running server.
3. Verify the service is running on loopback. If starting manually, first quit any existing Ollama server to avoid a port collision, then use `ollama serve` in the configured environment.
4. In PowerShell:
```powershell
ollama --version
ollama pull qwen2.5:1.5b
ollama list
Invoke-RestMethod -Uri http://localhost:11434/api/tags
```
The selected tag must actually appear. The initial model pull requires internet; inference with a downloaded local model can run offline when cloud is disabled.

## Implemented configuration
| Setting | Default / rule |
|---|---|
| OllamaOptions.BaseUri | http://localhost:11434/; HTTP(S) loopback origin only |
| OllamaOptions.ChatEndpoint | /api/chat relative to the origin |
| OllamaOptions.DefaultModel | qwen2.5:1.5b; supplied by caller to SendAsync |
| OllamaOptions.RequestTimeout | 3 minutes; positive, at most 1 hour |
| Transport | Reusable client from OllamaHttpClientFactory, no proxy/redirect/cookies |
| System prompt | Optional custom instruction via Options, max 4,000 UTF-16 units |
| History | Full committed turns, no silent truncation; provider context limit still applies |

No credential or secret setting is required for the default local downloaded model. No remote URL or cloud support in this adapter. Options → Model and system prompt uses GET /api/tags to list server-reported supported names.

## Manual real API smoke test (Windows PowerShell)
Run only after checking cloud is disabled and the model is installed. Use non-sensitive demonstration text:

```powershell
$messages = @(@{ role = 'user'; content = 'My sample study topic is encapsulation. Reply briefly.' })
$body = @{ model = 'qwen2.5:1.5b'; messages = $messages; stream = $false } | ConvertTo-Json -Depth 5
$reply = Invoke-RestMethod -Uri http://localhost:11434/api/chat -Method Post -ContentType 'application/json' -Body $body -TimeoutSec 180
$reply.message.content
$messages += @{ role = 'assistant'; content = $reply.message.content }
$messages += @{ role = 'user'; content = 'What study topic did I mention?' }
$body = @{ model = 'qwen2.5:1.5b'; messages = $messages; stream = $false } | ConvertTo-Json -Depth 5
$followUp = Invoke-RestMethod -Uri http://localhost:11434/api/chat -Method Post -ContentType 'application/json' -Body $body -TimeoutSec 180
$followUp.message.content
```

Record date, Windows and Ollama versions, tag, response time and whether the second answer used context. This directly tests the Ollama runtime, **not** WinForms or the C# adapter. Do not invent model output. Phase 05 will use the same API via C#; then test actual desktop response, retry, cancellation and screenshots.

## Troubleshooting
- Command missing: verify installation and PATH.
- Connection refused: start Ollama and check port 11434.
- Model missing: use `ollama list`, pull the exact tag.
- Slow response: consider a smaller downloaded model or change the documented finite timeout at composition.
- Unexpected provider response: check compatible runtime version; no fabricated success.
- If local inference cannot run, discuss a separate cloud implementation, credentials and privacy before changing provider.

## Phase 05 App wiring
The application now uses `OllamaOptions.DefaultModel` and the default local endpoint in Program.Main. The fixed model is shown in the header; no runtime selector or remote endpoint configuration is exposed. Once the local service/model are ready, launch with `dotnet run --project src/Chatbot.App --configuration Release` and perform the real desktop checks in `USER_GUIDE.md`.

## Phase 06
The initial model remains qwen2.5:1.5b. Open Options to refresh the installed-model list; choose a reported model or retain the current model if unavailable. A reported tag may not support chat; provider errors remain recoverable. Names with obvious cloud suffixes or remote metadata are filtered, but this is not a substitute for disabling cloud features in Ollama. Changing model or prompt resets the current conversation after confirmation. No automatic pull or remote endpoint.

## Phase 07 C# live diagnostic
After verifying the server cloud-disable setting and downloaded default model, run `dotnet run --project tools/Chatbot.LiveCheck --configuration Release -- --confirm-local`. This uses the real production C# adapter and Core manager for model discovery and two chat turns; it reports whether the follow-up contains a fixed synthetic code. No model pull/start, raw reply log, or automatic CI execution. Exit code 2 means recall not demonstrated, not necessarily a transport failure. Then separately launch WinForms and complete [manual acceptance](MANUAL_ACCEPTANCE.md).
