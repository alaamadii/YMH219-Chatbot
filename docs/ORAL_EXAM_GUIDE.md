# Oral exam and live demonstration guide

Use this guide to understand the code before the instructor's short review. The explanations are based on the implementation; the demonstration requires a functioning Windows/Ollama setup. Do not memorize text without following the source.

## 2–3 minute demonstration
1. Show the GitHub README, architecture and verified Actions run.
2. Launch Windows Forms from the repo root; demonstrate the default installed local model.
3. Ask “My study topic is encapsulation. Explain briefly.” After a genuine answer, ask “Which topic did I mention?” Explain how previous roles and contents are sent in the next request.
4. If time permits, stop Ollama normally and try another message; show the actual error and recovered draft. Restart and retry.
5. Show the named classes below. Explain why the form is not responsible for HTTP or conversation history.

## Source navigation
| File | What to explain |
|---|---|
| `src/Chatbot.App/Program.cs` | Composition root: creates reusable client, adapter, manager, catalog/store and form |
| `src/Chatbot.App/Forms/MainForm.cs` | Native UI events, rendering and state |
| `src/Chatbot.App/Presentation/ChatSession.cs` | Async send, pending draft, status/error, cancellation and clear |
| `src/Chatbot.Core/ChatMessage.cs` | Validated immutable role/content model |
| `src/Chatbot.Core/Conversation.cs` | Ordered immutable snapshot of committed pairs |
| `src/Chatbot.Core/ConversationManager.cs` | Validation, snapshot, single active request, commit only on success |
| `src/Chatbot.Core/IChatService.cs` | Provider interface used by Core independent of concrete HTTP |
| `src/Chatbot.Infrastructure/Ollama/OllamaChatService.cs` | POST JSON, DTO mapping, deadline, typed errors |
| `src/Chatbot.Infrastructure/Ollama/BoundedJsonBody.cs` | Bounded response reader |
| `src/Chatbot.Infrastructure/Storage/JsonConversationStore.cs` | Explicit versioned JSON archive |
| `tests/Chatbot.Infrastructure.Tests/OllamaChatServiceTests.cs` | Fake HTTP verifies previous context and error handling |

## Likely questions and answer points

| Question | Answer points |
|---|---|
| What is the app's purpose? | Educational desktop chatbot with real local LLM and multi-turn context; not a scripted answer list. |
| Why is `IChatService` separate? | Abstraction; domain depends on contract rather than provider; test double can implement same interface. |
| Where is encapsulation? | Manager owns committed history and active-request token; private provider client/options; immutable messages and read-only conversation. |
| Where is polymorphism? | Interface injection: production Ollama adapter versus synthetic implementation in tests; common contract and dynamically dispatched implementation. |
| Do we need our own inheritance hierarchy? | No unnecessary hierarchy. WinForms MainForm derives from Form, and provider implementations implement interfaces. Composition is preferable here to artificial inheritance. |
| What does POST contain? | Selected model, ordered messages with roles and content, stream=false; JSON built with typed DTOs and System.Text.Json. |
| How does the chatbot remember? | Each new request receives previous committed user/assistant pairs plus the current user message (and optional system role). The application retains this collection, not assured unlimited model memory. |
| Why async/await? | I/O waits without synchronously blocking the UI event thread. Presentation state prevents concurrent conflicting sends and shows progress. |
| What happens on connection failure? | Typed failure and friendly message; preserve previous committed pairs and draft for retry, with no invented reply. |
| How does cancel/clear work? | Caller token cancels I/O; manager invalidates old requests on clear, rejects stale completions; form/session prevent conflicting state. |
| What is the 3-minute limit? | Linked request deadline including reading the response; cancellation is distinct from timeout. |
| How is data protected? | Loopback-only transport, no key, proxy/redirect/cookies disabled. Cloud features must be disabled on server. Explicit saved archive is plaintext; use non-sensitive inputs. |
| Does local mean guaranteed private? | No. The server must actually use a downloaded local model and disabled cloud configuration. |
| What did CI verify? | Real restore, warning-free Release build and 148 automated Core/Infrastructure/App state tests. Fake-provider tests do not prove a real model/UI run. |

## Brief Turkish explanations for the oral review
- **Soyutlama:** `IChatService` arayüzü sayesinde konuşma yönetimi, Ollama HTTP ayrıntılarına bağımlı değildir.
- **Kapsülleme:** `ConversationManager` konuşmanın güncel durumunu yönetir. Başarılı kullanıcı/asistan mesajları sıralı olarak saklanır; hata durumunda geçmiş değişmez.
- **Çok biçimlilik:** Gerçek Ollama servisi ve test servisi aynı arayüz üzerinden kullanılabilir.
- **Asenkron programlama:** `async/await` ile HTTP isteği beklenirken kullanıcı arayüzünü eşzamanlı olarak bloke etmeyiz; iptal ve zaman aşımı desteklenir.
- **Bağlam yönetimi:** Her yeni istekte önceki başarılı mesajlar rollerine göre sıralı biçimde JSON gövdesine eklenir.
- **Hata yönetimi:** Bağlantı, model ve cevap hataları ayrı sonuçlara dönüştürülür; kullanıcıya anlaşılır bildirim gösterilir.
- **Test:** Otomatik testler gerçek LLM olmadan çalışır. Gerçek Ollama bağlantısı ve Windows arayüzü ayrı olarak denenmelidir.

## Self-check before meeting the instructor
Explain one complete request from UI to provider and back, locate the test that asserts two-turn context, explain why a failed response cannot change the committed history, and distinguish actual runtime observations from CI evidence. See [manual acceptance](MANUAL_ACCEPTANCE.md) and [final checklist](SUBMISSION_CHECKLIST.md).
