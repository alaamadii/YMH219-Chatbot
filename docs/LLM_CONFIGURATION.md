# LLM Setup and Configuration Plan

## Proposed default
Ollama on the user's Windows computer, with `qwen2.5:1.5b` only as a **candidate**. Model is not installed by this repository.

## Planned prerequisites
1. Install Ollama from the official site on Windows; verify installation and how to start it.
2. Check that the service listens on loopback `http://localhost:11434`.
3. Run `ollama list`; if empty or required model absent, install the selected model using `ollama pull <model>`.
4. Record exact model tag, disk usage, memory needs, and observed response time.
5. Launch WinForms app and send test message. Service-unavailable UI must explain how to start Ollama.
6. Do not claim all model versions support all languages or hardware.

## Planned configuration
- `OllamaOptions.BaseUri`: defaults to loopback.
- `OllamaOptions.Model`: must be installed and nonempty.
- `RequestTimeout`: finite but allows local inference; user cancellation independent.
- `SystemPrompt` (optional): short role instruction, kept separate from user messages.
- `ContextLimit` (optional): explicit policy for many prior turns, never silently remove essential context.

## Model selection (optional)
Query installed models using `GET /api/tags`; display only returned tags. If no models: setup instructions instead of a false ready state. Model switch should reset or clearly label conversation context.

## Offline and alternatives
Ollama can work without internet after its model is downloaded. First installation/pull requires network. If unavailable, cloud API remains allowed by professor but needs a separate documented provider decision, secure credentials and consent to outbound text transfer.

## Troubleshooting pointers
`ollama --version`, `ollama list`, verify local service and security software, inspect port use, ensure enough disk/RAM, try smaller installed model, check endpoint JSON schema.
