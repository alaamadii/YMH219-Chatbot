using Chatbot.App.Forms;
using Chatbot.App.Presentation;
using Chatbot.Core;
using Chatbot.Infrastructure.Ollama;

namespace Chatbot.App;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Composition root: the form knows only presentation state, not HTTP/JSON implementation.
        using var client = OllamaHttpClientFactory.Create();
        var options = new OllamaOptions();
        var service = new OllamaChatService(client, options);
        var manager = new ConversationManager(service);
        var session = new ChatSession(manager, OllamaOptions.DefaultModel);

        using var form = new MainForm(session);
        Application.Run(form);
    }
}
