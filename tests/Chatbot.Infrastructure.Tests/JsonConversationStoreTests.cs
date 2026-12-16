using Chatbot.Core;
using Chatbot.Infrastructure.Storage;
using Xunit;

namespace Chatbot.Infrastructure.Tests;

public sealed class JsonConversationStoreTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "ymh219-chatbot-tests", Guid.NewGuid().ToString("N"));
    private string SavedPath => Path.Combine(_directory, "conversation.json");
    private JsonConversationStore Store => new(_directory);

    private static ConversationArchive Sample(string text = "مرحبا") =>
        new("qwen2.5:1.5b", "Study assistant",
            [new ChatMessage(MessageRole.User, text), new ChatMessage(MessageRole.Assistant, "Türkçe")]);

    [Fact]
    public async Task SaveLoadRoundTripPreservesUnicodeRolesAndSettings()
    {
        await Store.SaveAsync(Sample(), CancellationToken.None);
        var restored = await Store.LoadAsync(CancellationToken.None);

        Assert.Equal("qwen2.5:1.5b", restored.Model);
        Assert.Equal("Study assistant", restored.SystemPrompt);
        Assert.Equal(new[] { MessageRole.User, MessageRole.Assistant }, restored.Messages.Select(x => x.Role));
        Assert.Equal(new[] { "مرحبا", "Türkçe" }, restored.Messages.Select(x => x.Content));
        Assert.Single(Directory.GetFiles(_directory));
    }

    [Fact]
    public async Task ExplicitSaveReplacesPreviousCopyButCancelledSaveDoesNot()
    {
        await Store.SaveAsync(Sample("first"), CancellationToken.None);
        await Store.SaveAsync(Sample("second"), CancellationToken.None);
        using var source = new CancellationTokenSource();
        source.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() => Store.SaveAsync(Sample("third"), source.Token));

        Assert.Equal("second", (await Store.LoadAsync(CancellationToken.None)).Messages[0].Content);
        Assert.Single(Directory.GetFiles(_directory));
    }

    [Theory]
    [InlineData("not JSON")]
    [InlineData("""{"version":99,"model":"test","messages":[]}""")]
    [InlineData("""{"version":1,"model":"test","messages":[{"role":"assistant","content":"wrong"}]}""")]
    [InlineData("""{"version":1,"model":"test","messages":[{"role":"system","content":"wrong"},{"role":"assistant","content":"reply"}]}""")]
    [InlineData("""{"version":1,"model":"test","messages":[{"role":"user","content":null},{"role":"assistant","content":"reply"}]}""")]
    [InlineData("""{"version":1,"model":"model:cloud","messages":[]}""")]
    public async Task InvalidArchiveIsRejectedWithoutAlteringFile(string json)
    {
        Directory.CreateDirectory(_directory);
        await File.WriteAllTextAsync(SavedPath, json);

        await Assert.ThrowsAsync<InvalidDataException>(() => Store.LoadAsync(CancellationToken.None));
        Assert.Equal(json, await File.ReadAllTextAsync(SavedPath));
    }

    [Fact]
    public async Task OversizeFileIsRejected()
    {
        Directory.CreateDirectory(_directory);
        await using (var file = File.Create(SavedPath))
            file.SetLength(JsonConversationStore.MaxArchiveBytes + 1L);

        await Assert.ThrowsAsync<InvalidDataException>(() => Store.LoadAsync(CancellationToken.None));
    }

    [Fact]
    public async Task DeleteOnlyRemovesSavedSlotAndIsIdempotent()
    {
        await Store.SaveAsync(Sample(), CancellationToken.None);
        var other = Path.Combine(_directory, "other.txt");
        await File.WriteAllTextAsync(other, "unrelated");

        await Store.DeleteAsync(CancellationToken.None);
        await Store.DeleteAsync(CancellationToken.None);

        Assert.False(File.Exists(SavedPath));
        Assert.True(File.Exists(other));
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }
}
