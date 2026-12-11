using Sidio.Http.RequestContent;
using Sidio.Http.Serialization;

namespace Sidio.Http.Tests.RequestContent;

public sealed class DefaultHttpContentBuilderTests
{
    [Fact]
    public void ToHttpContent_ShouldReturnHttpContent()
    {
        // Arrange
        var expectedContent = new StringContent("Test content");
        var httpContentBuilder = new DefaultHttpContentBuilder
        {
            HttpContent = expectedContent
        };

        // Act
        var actualContent = httpContentBuilder.ToHttpContent(new SystemTextJsonSerializer());

        // Assert
        actualContent.Should().Be(expectedContent);
    }
}