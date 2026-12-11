using System.Text.Json;
using System.Text.Json.Serialization;
using Sidio.Http.Serialization;

namespace Sidio.Http.Tests.Serialization;

public sealed class SystemTextJsonSerializerTests
{
    [Fact]
    public void Constructor_ShouldInitializeWithDefaultOptions()
    {
        // Act
        var serializer = new SystemTextJsonSerializer();

        // Assert
        serializer.Should().NotBeNull();
        serializer.Options.Should().NotBeNull();
        serializer.Options.PropertyNamingPolicy.Should().Be(JsonNamingPolicy.CamelCase);
    }

    [Fact]
    public void Constructor_WithCustomOptions_ShouldInitializeWithProvidedOptions()
    {
        // Arrange
        var options = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true
        };

        // Act
        var serializer = new SystemTextJsonSerializer(options);

        // Assert
        serializer.Should().NotBeNull();
        serializer.Options.Should().BeSameAs(options);
    }

    [Fact]
    public void Serialize_ShouldReturnJsonString()
    {
        // Arrange
        var serializer = new SystemTextJsonSerializer();
        var obj = new { Message = "Hello", Number = 42 };

        // Act
        var json = serializer.Serialize(obj);

        // Assert
        json.Should().Be("{\"message\":\"Hello\",\"number\":42}");
    }

    [Fact]
    public void Deserialize_ShouldReturnObject()
    {
        // Arrange
        var serializer = new SystemTextJsonSerializer();
        var json = "{\"message\":\"Hello\",\"number\":42}";

        // Act
        var obj = serializer.Deserialize<TestModel>(json);

        // Assert
        obj.Should().NotBeNull();
        obj.Message.Should().Be("Hello");
        obj.Number.Should().Be(42);
    }

    [Fact]
    public void Deserialize_WhenJsonIsNull_ShouldReturnNull()
    {
        // Arrange
        var serializer = new SystemTextJsonSerializer();
        const string Json = "null";

        // Act
        var obj = serializer.Deserialize<TestModel>(Json);

        // Assert
        obj.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("invalid")]
    [InlineData("{")]
    [InlineData("{}")]
    [InlineData("[]")]
    public void Deserialize_WhenJsonIsInvalid_ShouldThrowException(string invalidJson)
    {
        // Arrange
        var serializer = new SystemTextJsonSerializer();

        // Act
        Action act = () => serializer.Deserialize<TestModel>(invalidJson);

        // Assert
        act.Should().Throw<JsonException>();
    }

    private sealed class TestModel
    {
        [JsonInclude]
        public required string Message { get; init; }

        [JsonInclude]
        public required int Number { get; init; }
    }
}