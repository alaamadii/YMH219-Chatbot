namespace Chatbot.Core;

public interface IModelCatalog
{
    Task<ModelCatalogResult> ListAsync(CancellationToken cancellationToken);
}

/// <summary>Provider-reported model names or one typed failure.</summary>
public sealed class ModelCatalogResult
{
    private ModelCatalogResult(IReadOnlyList<string> models, ChatError? error)
    {
        Models = models;
        Error = error;
    }

    public IReadOnlyList<string> Models { get; }
    public ChatError? Error { get; }
    public bool IsSuccess => Error is null;

    public static ModelCatalogResult Success(IEnumerable<string> models)
    {
        ArgumentNullException.ThrowIfNull(models);
        return new ModelCatalogResult(Array.AsReadOnly(models
            .Where(MessageValidator.IsValidModel)
            .Select(model => model.Trim())
            .Distinct(StringComparer.Ordinal)
            .OrderBy(model => model, StringComparer.Ordinal)
            .ToArray()), null);
    }

    public static ModelCatalogResult Failure(ChatError error) =>
        new(Array.AsReadOnly(Array.Empty<string>()), error);
}
