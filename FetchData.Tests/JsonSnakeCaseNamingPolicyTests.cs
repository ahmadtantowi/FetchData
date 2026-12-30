using FetchData.Serialization;
using Xunit;

namespace FetchData.Tests;

public class JsonSnakeCaseNamingPolicyTests
{
    [Theory]
    [InlineData(null, null)]
    [InlineData("", "")]
    [InlineData("DisplayName", "display_name")]
    [InlineData("URLValue", "url_value")]
    // Preserve current underscore behavior; deduplication belongs in a separate change.
    [InlineData("Already_Snake", "already__snake")]
    [InlineData("Hello World", "hello_world")]
    public void ConvertName_UsesSnakeCase(string? input, string? expected)
    {
        var result = JsonSnakeCaseNamingPolicy.Instance.ConvertName(input!);

        Assert.Equal(expected, result);
    }
}
