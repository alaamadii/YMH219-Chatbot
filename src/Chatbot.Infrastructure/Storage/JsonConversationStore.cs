using System.Text.Json;
using Chatbot.Core;

namespace Chatbot.Infrastructure.Storage;

/// <summary>One explicit, versioned local archive slot. Never saves automatically.</summary>
public sealed class JsonConversationStore : IConversationStore
{
    public const int MaxArchiveBytes = 4 * 1024 * 1024;
    private const int SchemaVersion = 1;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web) { WriteIndented = true };
    private readonly string _path;

    public JsonConversationStore(string directory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(directory);
        _path = Path.Combine(Path.GetFullPath(directory), "conversation.json");
    }

    public async Task SaveAsync(ConversationArchive archive, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(archive);
        cancellationToken.ThrowIfCancellationRequested();

        // Bound the pre-serialization allocation as well as the encoded file size.
        if (archive.Messages.Sum(message => (long)message.Content.Length + 32) > MaxArchiveBytes)
            throw new InvalidDataException("Conversation exceeds the archive limit.");

        var dto = new ArchiveDto
        {
            Version = SchemaVersion,
            Model = archive.Model,
            SystemPrompt = archive.SystemPrompt,
            Messages = archive.Messages.Select(message => new MessageDto
            {
                Role = message.Role == MessageRole.User ? "user" : "assistant",
                Content = message.Content
            }).ToArray()
        };
        var bytes = JsonSerializer.SerializeToUtf8Bytes(dto, JsonOptions);
        if (bytes.Length > MaxArchiveBytes)
            throw new InvalidDataException("Conversation exceeds the archive limit.");

        var directory = Path.GetDirectoryName(_path)!;
        Directory.CreateDirectory(directory);
        var temporary = Path.Combine(directory, $".conversation-{Guid.NewGuid():N}.tmp");

        try
        {
            await using (var stream = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write,
                FileShare.None, 4096, FileOptions.Asynchronous))
            {
                await stream.WriteAsync(bytes, cancellationToken).ConfigureAwait(false);
                await stream.FlushAsync(cancellationToken).ConfigureAwait(false);
            }

            cancellationToken.ThrowIfCancellationRequested();
            // Same-directory move replaces only after the new file is fully written.
            File.Move(temporary, _path, overwrite: true);
        }
        finally
        {
            try { File.Delete(temporary); }
            catch (IOException) { /* Temporary cleanup is best-effort. */ }
            catch (UnauthorizedAccessException) { /* Do not mask the primary outcome. */ }
        }
    }

    public async Task<ConversationArchive> LoadAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        await using var stream = new FileStream(_path, FileMode.Open, FileAccess.Read,
            FileShare.Read, 4096, FileOptions.Asynchronous);
        var length = stream.Length;
        if (length <= 0 || length > MaxArchiveBytes)
            throw new InvalidDataException("Archive size is invalid.");

        var bytes = new byte[(int)length];
        await stream.ReadExactlyAsync(bytes, cancellationToken).ConfigureAwait(false);
        if (stream.Length != length)
            throw new InvalidDataException("Archive changed during reading.");

        try
        {
            var dto = JsonSerializer.Deserialize<ArchiveDto>(bytes, JsonOptions);
            if (dto?.Version != SchemaVersion || dto.Model is null || dto.Messages is null)
                throw new InvalidDataException("Archive schema is invalid or unsupported.");

            var messages = dto.Messages.Select(message =>
            {
                if (message is null || message.Content is null)
                    throw new InvalidDataException("Archive contains an invalid message.");

                return new ChatMessage(message.Role switch
                {
                    "user" => MessageRole.User,
                    "assistant" => MessageRole.Assistant,
                    _ => throw new InvalidDataException("Archive contains an invalid role.")
                }, message.Content);
            }).ToArray();

            cancellationToken.ThrowIfCancellationRequested();
            return new ConversationArchive(dto.Model, dto.SystemPrompt, messages);
        }
        catch (JsonException)
        {
            throw new InvalidDataException("Archive JSON is invalid.");
        }
        catch (ArgumentException)
        {
            throw new InvalidDataException("Archive contains invalid settings or messages.");
        }
    }

    public Task DeleteAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        try { File.Delete(_path); }
        catch (DirectoryNotFoundException) { /* No saved slot exists. */ }
        return Task.CompletedTask;
    }

    private sealed class ArchiveDto
    {
        public ArchiveDto() { }
        public int Version { get; init; }
        public string? Model { get; init; }
        public string? SystemPrompt { get; init; }
        public MessageDto?[]? Messages { get; init; }
    }

    private sealed class MessageDto
    {
        public MessageDto() { }
        public string? Role { get; init; }
        public string? Content { get; init; }
    }
}
