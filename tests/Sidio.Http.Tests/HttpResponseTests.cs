using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Sidio.Http.Serialization;

namespace Sidio.Http.Tests;

public sealed class HttpResponseTests
{
    [Theory]
    [InlineData(HttpStatusCode.OK)]
    [InlineData(HttpStatusCode.Accepted)]
    [InlineData(299)]
    public async Task CreateAsync_ShouldCreateHttpResponse(int httpStatusCode)
    {
        // Arrange
        var request = new HttpRequest();

        var httpResponseMessage = new HttpResponseMessage((HttpStatusCode)httpStatusCode)
        {
            Content = new StringContent("{\"message\":\"Hello, World!\"}", Encoding.UTF8, "application/json")
        };

        // Act
        using var httpResponse = await HttpResponse.CreateAsync(
            request,
            httpResponseMessage,
            new SystemTextJsonSerializer(),
            TestContext.Current.CancellationToken);

        // Assert
        httpResponse.StatusCode.Should().Be(httpStatusCode);
        httpResponse.IsSuccessStatusCode.Should().BeTrue();
        httpResponse.HttpRequestError.Should().BeNull();
        httpResponse.AsString().Should().Be("{\"message\":\"Hello, World!\"}");
        httpResponse.AsJson<TestModel>().Should().BeEquivalentTo(new TestModel { Message = "Hello, World!" });
        httpResponse.AsByteArray().Should().BeEquivalentTo([.. "{\"message\":\"Hello, World!\"}"u8]);
    }

    [Fact]
    public async Task AsJson_WhenResponseIsNotJson_ShouldThrowException()
    {
        // Arrange
        var request = new HttpRequest();

        var httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("This is not JSON", Encoding.UTF8, "text/plain")
        };

        var httpResponse = await HttpResponse.CreateAsync(
            request,
            httpResponseMessage,
            new SystemTextJsonSerializer(),
            TestContext.Current.CancellationToken);

        // Act
        Action act = () => httpResponse.AsJson<TestModel>();

        // Assert
        act.Should().Throw<JsonException>();
    }

    [Fact]
    public async Task AsJson_WhenResponseIsEmpty_ShouldThrowException()
    {
        // Arrange
        var request = new HttpRequest();

        var httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(string.Empty, Encoding.UTF8, "application/json")
        };

        var httpResponse = await HttpResponse.CreateAsync(
            request,
            httpResponseMessage,
            new SystemTextJsonSerializer(),
            TestContext.Current.CancellationToken);

        // Act
        Action act = () => httpResponse.AsJson<TestModel>();

        // Assert
        act.Should().Throw<JsonException>();
    }

    [Fact]
    public async Task AsJson_WhenResponseIsJsonNull_ShouldReturnNull()
    {
        // Arrange
        var request = new HttpRequest();

        var httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("null", Encoding.UTF8, "application/json")
        };

        var httpResponse = await HttpResponse.CreateAsync(
            request,
            httpResponseMessage,
            new SystemTextJsonSerializer(),
            TestContext.Current.CancellationToken);

        // Act
        var result = httpResponse.AsJson<TestModel>();

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task AsJson_WhenResponseIsNull_ShouldThrowException()
    {
        // Arrange
        var request = new HttpRequest();

        var httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = null
        };

        var httpResponse = await HttpResponse.CreateAsync(
            request,
            httpResponseMessage,
            new SystemTextJsonSerializer(),
            TestContext.Current.CancellationToken);

        // Act
        Action act = () => httpResponse.AsJson<TestModel>();

        // Assert
        act.Should().Throw<JsonException>();
    }

    [Fact]
    public void AsJson_WhenNoResponse_ShouldThrowNoResponseDataException()
    {
        // Arrange
        var request = new HttpRequest();
        var exception = new HttpRequestException(HttpRequestError.ConnectionError);
        var httpResponse = HttpResponse.Create(
            request,
            exception);

        // Act
        Action act = () => httpResponse.AsJson<TestModel>();

        // Assert
        act.Should().Throw<NoResponseDataException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("test")]
    public async Task AsString_WhenResponseHasValue_ShouldReturnValue(string value)
    {
        // Arrange
        var request = new HttpRequest();
        var httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(value)
        };
        var httpResponse = await HttpResponse.CreateAsync(
            request,
            httpResponseMessage,
            new SystemTextJsonSerializer(),
            TestContext.Current.CancellationToken);

        // Act
        var result = httpResponse.AsString();

        // Assert
        result.Should().Be(value);
    }

    [Fact]
    public void AsString_WhenNoResponse_ShouldThrowNoResponseDataException()
    {
        // Arrange
        var request = new HttpRequest();
        var exception = new HttpRequestException(HttpRequestError.ConnectionError);
        var httpResponse = HttpResponse.Create(
            request,
            exception);

        // Act
        Action act = () => httpResponse.AsString();

        // Assert
        act.Should().Throw<NoResponseDataException>();
    }

    [Fact]
    public async Task AsByteArray_WhenResponseHasValue_ShouldReturnValue()
    {
        // Arrange
        var request = new HttpRequest();
        var value = new byte[] { 1, 2, 3, 4, 5 };
        var httpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(value)
        };
        var httpResponse = await HttpResponse.CreateAsync(
            request,
            httpResponseMessage,
            new SystemTextJsonSerializer(),
            TestContext.Current.CancellationToken);

        // Act
        var result = httpResponse.AsByteArray();

        // Assert
        result.Should().BeEquivalentTo(value);
    }

    [Fact]
    public void AsByteArray_WhenNoResponse_ShouldThrowNoResponseDataException()
    {
        // Arrange
        var request = new HttpRequest();
        var exception = new HttpRequestException(HttpRequestError.ConnectionError);
        var httpResponse = HttpResponse.Create(
            request,
            exception);

        // Act
        Action act = () => httpResponse.AsByteArray();

        // Assert
        act.Should().Throw<NoResponseDataException>();
    }

    private sealed class TestModel
    {
        [JsonInclude]
        public string Message { get; init; } = string.Empty;
    }
}