using Chatbot.App.Forms;
using Chatbot.App.Presentation;
using Chatbot.Core;
using Chatbot.Infrastructure.Ollama;
using Chatbot.Infrastructure.Storage;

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
        var catalog = new OllamaModelCatalog(client, options);
        var directory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "YMH219-Chatbot");
        var store = new JsonConversationStore(directory);
        var session = new ChatSession(manager, OllamaOptions.DefaultModel, catalog, store);

        using var form = new MainForm(session);
        Application.Run(form);
    }
}
