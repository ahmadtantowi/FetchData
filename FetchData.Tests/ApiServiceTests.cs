using System.Globalization;
using System.Net;
using System.Net.Http;
using System.Text;
using FetchData.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Refit;
using Xunit;

namespace FetchData.Tests;

public class ApiServiceTests
{
    [Fact]
    public void AddApiServices_RegistersExportedModuleInterfaces()
    {
        using var provider = new ServiceCollection()
            .AddApiServices(CreateConfiguration())
            .BuildServiceProvider();

        Assert.IsType<ApiService<ITestUserApi>>(provider.GetService<IApiService<ITestUserApi>>());
        Assert.IsType<ApiService<ITestSearchApi>>(provider.GetService<IApiService<ITestSearchApi>>());
        Assert.Null(provider.GetService<IApiService<ITestModule>>());
        Assert.Null(provider.GetService<IApiService<IUnrelatedApi>>());
    }

    [Theory]
    [InlineData("en-US", "en-US")]
    [InlineData("", null)]
    public async Task Initiated_BuildsConfiguredClient(string cultureName, string? expectedAcceptLanguage)
    {
        var originalCulture = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = string.IsNullOrEmpty(cultureName)
            ? CultureInfo.InvariantCulture
            : CultureInfo.GetCultureInfo(cultureName);

        try
        {
            var handler = new RecordingHandler();
            var services = new ServiceCollection();
            services.AddSingleton(handler);
            services.AddApiServices(CreateConfiguration(typeof(RecordingHandler)));

            using var provider = services.BuildServiceProvider();
            var service = provider.GetRequiredService<IApiService<ITestUserApi>>();

            var user = await service.Initiated.GetUser("ada");

            Assert.Equal("Ada Lovelace", user.DisplayName);
            Assert.NotNull(handler.Request);
            Assert.Equal("https://example.test/users/ada", handler.Request.RequestUri?.ToString());

            if (expectedAcceptLanguage is null)
                Assert.Empty(handler.Request.Headers.AcceptLanguage);
            else
                Assert.Contains(handler.Request.Headers.AcceptLanguage, header => header.Value == expectedAcceptLanguage);
        }
        finally
        {
            CultureInfo.CurrentCulture = originalCulture;
        }
    }

    private static ApiServiceConfiguration CreateConfiguration(Type? handler = null) => new()
    {
        Configuration = new ApiConfiguration(
            "https://example.test",
            30,
            Serialization.SerializeNamingProperty.SnakeCase),
        DelegatingHandler = handler,
        Modules = new[] { typeof(ITestModule) }
    };
}

public interface ITestModule
{
}

public interface ITestUserApi : ITestModule
{
    [Get("/users/{username}")]
    Task<TestUser> GetUser(string username);
}

public interface ITestSearchApi : ITestModule
{
}

public interface IUnrelatedApi
{
}

public class TestUser
{
    public string? DisplayName { get; set; }
}

internal sealed class RecordingHandler : DelegatingHandler
{
    public HttpRequestMessage? Request { get; private set; }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        Request = request;

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                "{\"display_name\":\"Ada Lovelace\"}",
                Encoding.UTF8,
                "application/json")
        };

        return Task.FromResult(response);
    }
}
