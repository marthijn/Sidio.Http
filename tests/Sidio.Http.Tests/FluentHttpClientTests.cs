#if NET10_0
using System.Net.Http.Json;
#endif
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Logging.Abstractions;
using Sidio.Http.Serialization;

namespace Sidio.Http.Tests;

public sealed class FluentHttpClientTests
{
    [Fact]
    public void WithRequest_ShouldSetRequestProperty()
    {
        // Arrange
        var httpClient = new FluentHttpClient(new HttpClient(), new SystemTextJsonSerializer(), NullLogger<FluentHttpClient>.Instance);
        var httpRequest = new HttpRequest();

        // Act
        var client = httpClient.WithRequest(httpRequest);

        // Assert
        client.Should().BeSameAs(httpClient);
        httpClient.Request.Should().BeSameAs(httpRequest);
    }

    [Theory]
    [InlineData("utf-8")]
    [InlineData("ascii")]
    public async Task SendAsync_WithStringResponse_ShouldSendRequestAndReturnResponse(string encoding)
    {
        // Arrange
        var httpRequest = new HttpRequest(HttpMethod.Get, new Url().WithScheme("https").WithHost("example.com"));

        var encodingInstance = Encoding.GetEncoding(encoding);
        var httpResponseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = new StringContent("{\"message\":\"Hello, World!\"}", encodingInstance, "application/json")
        };

        var mockHttp = new MockHttpMessageHandler();

        mockHttp.When("https://example.com/*")
            .With(x => x.Method == HttpMethod.Get)
            .Respond(_ => httpResponseMessage);

        var httpClient = new FluentHttpClient(mockHttp.ToHttpClient(), new SystemTextJsonSerializer(), NullLogger<FluentHttpClient>.Instance)
            .WithRequest(httpRequest);

        // Act
        var responseData = await httpClient.SendAsync(TestContext.Current.CancellationToken);

        // Assert
        responseData.Should().NotBeNull();
        responseData.StatusCode.Should().Be(200);
        responseData.AsString().Should().Be("{\"message\":\"Hello, World!\"}");
    }

    [Fact]
    public async Task SendAsync_WithJsonResponse_ShouldSendRequestAndReturnResponse()
    {
        // Arrange
        var httpRequest = new HttpRequest(HttpMethod.Get, new Url().WithScheme("https").WithHost("example.com"));

        var model = new TestModel { Message = "Hello, World!", Number = 42 };
        var httpResponseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
        {
            Content = JsonContent.Create(model)
        };

        var mockHttp = new MockHttpMessageHandler();

        mockHttp.When("https://example.com/*")
            .With(x => x.Method == HttpMethod.Get)
            .Respond(_ => httpResponseMessage);

        var httpClient = new FluentHttpClient(mockHttp.ToHttpClient(), new SystemTextJsonSerializer(), NullLogger<FluentHttpClient>.Instance)
            .WithRequest(httpRequest);

        // Act
        var responseData = await httpClient.SendAsync(TestContext.Current.CancellationToken);

        // Assert
        responseData.Should().NotBeNull();
        responseData.StatusCode.Should().Be(200);
        responseData.AsJson<TestModel>().Should().NotBeNull().And.BeEquivalentTo(model);
    }

    [Fact]
    public async Task SendAsync_BadRequest_()
    {
        // Arrange
        var httpRequest = new HttpRequest(HttpMethod.Get, new Url().WithScheme("https").WithHost("example.com"));

        var httpResponseMessage = new HttpResponseMessage(System.Net.HttpStatusCode.BadRequest);

        var mockHttp = new MockHttpMessageHandler();

        mockHttp.When("https://example.com/*")
            .With(x => x.Method == HttpMethod.Get)
            .Respond(_ => httpResponseMessage);

        var httpClient = new FluentHttpClient(mockHttp.ToHttpClient(), new SystemTextJsonSerializer(), NullLogger<FluentHttpClient>.Instance)
            .WithRequest(httpRequest);

        // Act
        var responseData = await httpClient.SendAsync(TestContext.Current.CancellationToken);

        // Assert
        responseData.Should().NotBeNull();
        responseData.StatusCode.Should().Be(400);
    }

    private sealed class TestModel
    {
        [JsonInclude]
        public required string Message { get; init; }

        [JsonInclude]
        public int? Number { get; init; }
    }
}