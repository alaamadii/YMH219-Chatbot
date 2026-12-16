using Chatbot.Core;
using Chatbot.Infrastructure.Ollama;

if (args.Length != 1 || args[0] != "--confirm-local")
{
    Console.Error.WriteLine("Use --confirm-local only after confirming a running Ollama server with cloud disabled and qwen2.5:1.5b downloaded.");
    Console.Error.WriteLine("This sends two synthetic prompts to localhost:11434; it never starts or pulls a model.");
    return 1;
}

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cancellation.Cancel();
};
using var client = OllamaHttpClientFactory.Create();
var options = new OllamaOptions();
var model = OllamaOptions.DefaultModel;
var catalog = await new OllamaModelCatalog(client, options).ListAsync(cancellation.Token);
if (!catalog.IsSuccess)
{
    Console.Error.WriteLine($"Model discovery failed: {catalog.Error}");
    return cancellation.IsCancellationRequested ? 130 : 1;
}

if (!catalog.Models.Contains(model, StringComparer.Ordinal))
{
    Console.Error.WriteLine($"Required downloaded model not reported: {model}");
    return 1;
}

Console.WriteLine($"Model reported by local server: {model}");
var manager = new ConversationManager(new OllamaChatService(client, options));
const string code = "violet-orbit-42";
var first = await manager.SendAsync($"Remember this synthetic code for the next question: {code}. Reply only OK.",
    model, cancellation.Token);
if (!first.IsSuccess)
{
    Console.Error.WriteLine($"First chat request failed: {first.Error}");
    return cancellation.IsCancellationRequested ? 130 : 1;
}

Console.WriteLine("First actual assistant response received.");
var second = await manager.SendAsync("What was the exact synthetic code I asked you to remember? Reply with only that code.",
    model, cancellation.Token);
if (!second.IsSuccess)
{
    Console.Error.WriteLine($"Follow-up request failed: {second.Error}");
    return cancellation.IsCancellationRequested ? 130 : 1;
}

Console.WriteLine($"Two actual chat replies received; committed messages: {manager.Current.Messages.Count}.");
if (manager.Current.Messages.Count != 4 ||
    !second.AssistantMessage!.Content.Contains(code, StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine("Context recall not demonstrated. Model output can vary; inspect with a manual GUI test.");
    return 2;
}

Console.WriteLine("Context recall demonstrated: the actual follow-up contains the synthetic code.");
Console.WriteLine("This checks the real C# provider and conversation manager, not the Windows Forms interface.");
return 0;
