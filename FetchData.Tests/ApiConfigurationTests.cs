using FetchData.Serialization;
using Xunit;

namespace FetchData.Tests;

public class ApiConfigurationTests
{
    [Fact]
    public void DefaultConstructor_UsesDocumentedDefaults()
    {
        var configuration = new ApiConfiguration();

        Assert.Null(configuration.Host);
        Assert.Equal(180, configuration.Timeout);
        Assert.Equal(SerializeNamingProperty.Default, configuration.SerializeMode);
    }

    [Fact]
    public void Constructor_AssignsProvidedValues()
    {
        var configuration = new ApiConfiguration(
            "https://api.example.test",
            30,
            SerializeNamingProperty.SnakeCase);

        Assert.Equal("https://api.example.test", configuration.Host);
        Assert.Equal(30, configuration.Timeout);
        Assert.Equal(SerializeNamingProperty.SnakeCase, configuration.SerializeMode);
    }
}
