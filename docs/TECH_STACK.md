# Technical Stack and Version Policy

> Verified through Phase 07: .NET SDK 10.0.405 on Windows CI, 148 passing automated cases. Production uses built-in .NET HTTP and JSON APIs.

| Component | Candidate | Reason |
|---|---|---|
| Language | C# | Professor's environment |
| Desktop | Windows Forms | Required |
| Runtime/SDK | .NET 10, `global.json` baseline 10.0.100 | SDK roll-forward `latestFeature`; Phase 02 CI passed |
| LLM runtime | Ollama localhost | Free local inference; no cloud API key by default |
| LLM model | qwen2.5:1.5b (default) | Download separately; verify availability/disk/RAM |
| HTTP | System.Net.Http.HttpClient | Required POST/async |
| JSON | System.Text.Json | Required serialization |
| Storage | List<ChatMessage> | Required in-memory ordered context |
| Optional persistence | System.Text.Json under LocalAppData | Avoid repository-tracked chat |
| Testing | xUnit 2.9.3; runner 3.1.4; Microsoft.NET.Test.Sdk 17.14.1 | Package versions restored/tested in Phase 02 CI |
| CI | GitHub Actions windows-latest | Windows build/test feedback |
| Project | `Chatbot.slnx` | Seven projects (three production, three tests, one live diagnostic) |
| UI | TableLayoutPanel/WinForms controls | Responsive, simple for student |

## Runtime policy
- Verify `dotnet --info`, installed Windows Forms tooling, Visual Studio compatibility and NuGet versions at Phase 02.
- If local SDK unavailable, use Windows GitHub Actions for restore/build/test, and mark actual GUI execution separately pending.
- Record exact versions **after** successful restore/build, never invent package versions.
- `qwen2.5:1.5b` is a proposed Ollama tag, not evidence that the model is installed. Model response quality, inference speed and disk/RAM need real measurement.

## Provider choices
The assignment permits Ollama or a cloud API. Ollama is preferred for zero key billing and local demonstration. If machine capacity is inadequate, a cloud service is allowed only with student-approved provider, documented account/cost, secrets storage and no committed key. No automatic fallbacks that send conversations externally.

## Performance and privacy
Local inference can take significant time; configure sensible user-cancellable timeout and visible progress. Limit context growth deliberately; truncation/summarization must not silently distort conversation. No chat content in logs.

## Phase 02 actual configuration
- `Chatbot.App`: `net10.0-windows` with Windows Forms and `EnableWindowsTargeting=true`.
- `Chatbot.Core`, `Chatbot.Infrastructure`, both xUnit test projects: `net10.0`.
- Shared `Directory.Build.props`: nullable reference types, implicit using directives and deterministic builds.
- SDK baseline: 10.0.100 with `latestFeature` roll-forward; CI installs `10.0.x`.
- CI runner: `windows-latest`, checkout/setup-dotnet/upload-artifact v4 (configured).
- Local runtime has no `dotnet`; Windows CI must establish whether selected versions restore and build. Ollama/model are not installed or tested here.

Phase 02 CI run 49729407722 completed successfully. Phase 03 requires no new runtime or NuGet dependency; only standard .NET collections, async/cancellation and synchronization APIs. The local workspace still has no `dotnet`; GUI and model verification remain manual gates.

The Phase 04 adapter uses `System.Net.Http`, `System.Net.Http.Json`, `System.Text.Json`, linked cancellation tokens and `HttpMessageHandler` test doubles. Default local model tag was checked against the official library, but the model is not installed or live-tested here.

Phase 05 uses native WinForms TableLayoutPanel, RichTextBox, TextBox, Button, Label and ProgressBar with no additional runtime packages. `Chatbot.App.Tests` is a sixth solution project targeting net10.0-windows using the existing xUnit versions. Manual visual and model verification still required.

Phase 06 requires no new NuGet dependencies. Uses standard .NET System.Text.Json and asynchronous FileStream for versioned JSON, existing HttpClient for GET /api/tags, native ComboBox/ContextMenuStrip for optional configuration. Phase 05 Windows CI passed; Phase 06 CI and manual verification are pending.

Phase 07 added a net10.0 diagnostic console project without new NuGet dependencies, response limits and strict build. [Merged main CI](https://github.com/alaamadii/YMH219-Chatbot/actions/runs/49745023956) verified all seven projects and 148 automated tests. No runtime package/source change in Phase 08.
