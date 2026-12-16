using Xunit;

namespace Chatbot.Core.Tests;

public sealed class ArchitectureTests
{
    [Fact]
    public void AssemblyHasExpectedName()
    {
        Assert.Equal("Chatbot.Core", typeof(global::Chatbot.Core.AssemblyMarker).Assembly.GetName().Name);
    }

    [Fact]
    public void AssemblyDoesNotDependOnForbiddenLayers()
    {
        var references = typeof(global::Chatbot.Core.AssemblyMarker).Assembly.GetReferencedAssemblies();
        Assert.DoesNotContain(references, reference => reference.Name is "Chatbot.App" or "System.Windows.Forms" or "Chatbot.Infrastructure");
    }
}
