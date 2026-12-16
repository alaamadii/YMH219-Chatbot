# Security and Privacy

## Provider boundary
Default design is local Ollama loopback `http://localhost:11434`; this is a proposal, not a claim that data never leaves the user's device under every configuration. A future cloud/remote endpoint would send text externally and needs visible disclosure.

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
