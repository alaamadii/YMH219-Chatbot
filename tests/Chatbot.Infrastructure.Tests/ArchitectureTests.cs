using Xunit;

namespace Chatbot.Infrastructure.Tests;

public sealed class ArchitectureTests
{
    [Fact]
    public void AssemblyHasExpectedName()
    {
        Assert.Equal("Chatbot.Infrastructure", typeof(global::Chatbot.Infrastructure.AssemblyMarker).Assembly.GetName().Name);
    }

    [Fact]
    public void AssemblyDoesNotDependOnForbiddenLayers()
    {
        var references = typeof(global::Chatbot.Infrastructure.AssemblyMarker).Assembly.GetReferencedAssemblies();
        Assert.DoesNotContain(references, reference => reference.Name is "Chatbot.App" or "System.Windows.Forms");
    }
}
