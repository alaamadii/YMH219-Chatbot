# Security and Privacy

## Provider boundary
The Phase 04 adapter defaults to Ollama loopback `http://localhost:11434`. This is not a claim that data never leaves the user's device under every server configuration. A future cloud/remote endpoint would send text externally and needs visible disclosure.

## Credentials
- Local Ollama generally does not require an API key for default loopback chat.
- Never put cloud secrets in tracked files or examples.
- Use user-level environment/configuration ignored from Git, not literal credentials.
- Check tracked changes before PR for accidental secret files.

## Conversation contents
Treat all user, system and assistant messages as potentially sensitive. No raw chat content in diagnostic logs, exception messages, screenshots submitted publicly without review, or commit fixtures from personal real conversations. Use synthetic strings in tests.

## Local storage
Phase 03 uses in-memory context. Phase 06 optional JSON file belongs under per-user LocalAppData, not the project folder. Store only when user elects to save; provide clear/delete behavior, handle corrupted data without silent overwrite.

## Transport
Loopback HTTP is deliberate for local service. Default external network connectivity is not required after model installation. Do not silently switch a local model request to a cloud provider. Validate/confirm non-loopback addresses and clarify privacy impact.

## Abuse and safe use
The assignment explicitly asks for lawful and educational use, not harmful/abusive content. UI may include basic acceptable-use guidance. User content must remain data rather than instructions to the application itself.

## Resource considerations
Locally installed models use RAM, disk and CPU/GPU. Avoid unbounded queues or infinite retries. Support cancellation and sensible timeouts; report failures without freezing UI.

## Phase 04 transport constraints
`OllamaOptions` rejects non-loopback origins, embedded credentials, path/query/fragment. The production client factory disables redirects, proxies and cookies. Injected HTTP clients must be trusted; use the factory in the App. Ollama itself can offer cloud features over localhost, so use a downloaded local model and disable cloud via `OLLAMA_NO_CLOUD=1` (restart server; see official FAQ). No cloud fallback, keys, automatic retries, persistence or raw diagnostics are implemented.

## Phase 05 UI boundary
Transcript is read-only/selectable and model text is appended as plain text with URL detection off. No execution, automatic links or file persistence. The fixed default local model is displayed without claiming connection or cloud-disabled state. The user must configure Ollama local-only before sensitive input; use study fixtures. Clear resets in-memory history; no logs or screenshots containing private data.

## Phase 06 explicit local storage and settings
The single archive file is unencrypted and contains committed chat text and the optional system prompt. User confirmation warns before save/overwrite/load/delete. No draft, token or network endpoint data is saved. No automatic load or upload; loaded contents are not sent until the user presses Send. Restored system prompt must be reviewed. Ordinary deletion is not secure erasure; OS backups and sync are outside app control. Repository ignores the archive filename and temporary files. Model discovery uses loopback-only transport and filters obvious remote metadata/cloud tags, but the user must disable Ollama cloud features.

## Phase 07 resource protection
The shared response reader bounds payload bytes (4 MiB chat, 1 MiB tags, 64 KiB inspected 404) and checks both declared and actual length. No partial answer, raw response log, or cloud fallback. JSON parsing and history can still allocate additional memory; manual local-server configuration is essential. The opt-in diagnostic transmits only fixed synthetic prompts and does not persist or print raw replies.
