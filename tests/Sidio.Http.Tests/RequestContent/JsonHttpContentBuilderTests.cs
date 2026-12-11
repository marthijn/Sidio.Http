using System.Text.Json.Serialization;
using Sidio.Http.RequestContent;
using Sidio.Http.Serialization;

namespace Sidio.Http.Tests.RequestContent;

public sealed class JsonHttpContentBuilderTests
{
    [Fact]
    public async Task ToHttpContent_ShouldReturnJsonHttpContent()
    {
        // Arrange
        var content = new TestModel { Message = "Test", Number = 42 };
        var jsonSerializer = new SystemTextJsonSerializer();
        var builder = new JsonHttpContentBuilder<TestModel> { Content = content };

        // Act
        var httpContent = builder.ToHttpContent(jsonSerializer);

        // Assert
        httpContent.Should().NotBeNull();
        httpContent.Should().BeOfType<StringContent>();

        var expectedJson = jsonSerializer.Serialize(content);
        var actualJson = await httpContent.ReadAsStringAsync(TestContext.Current.CancellationToken);
        actualJson.Should().Be(expectedJson);

        httpContent.Headers.ContentType.Should().NotBeNull();
        httpContent.Headers.ContentType.MediaType.Should().Be("application/json");
    }

    private sealed class TestModel
    {
        [JsonInclude]
        public required string Message { get; init; }

        [JsonInclude]
        public required int Number { get; init; }
    }
}