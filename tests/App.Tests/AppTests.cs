using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

namespace App.Tests;

public class AppTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient client = factory.CreateClient();
    private readonly CancellationToken cancel = TestContext.Current.CancellationToken;

    [Fact]
    public async Task Health()
    {
        Assert.Equal("Healthy", await client.GetStringAsync("/health", cancel));
    }

    [Theory]
    [InlineData("/", "<h1>Hello, World!</h1>")]
    [InlineData("/?name=", "<h1>Hello, World!</h1>")]
    [InlineData("/?name=Amy", "<h1>Hello, Amy!</h1>")]
    [InlineData("/?name=<b>", "<h1>Hello, &lt;b&gt;!</h1>")]
    public async Task Page(string url, string heading)
    {
        Assert.Contains(heading, await client.GetStringAsync(url, cancel));
    }

    [Theory]
    [InlineData("/hello", "Hello, World!")]
    [InlineData("/hello?name=Amy", "Hello, Amy!")]
    public async Task Hello(string url, string message)
    {
        Assert.Equal($$"""{"message":"{{message}}"}""", await client.GetStringAsync(url, cancel));
    }

    [Fact]
    public async Task HelloRejectsAnEmptyName()
    {
        using var response = await client.GetAsync("/hello?name=", cancel);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
