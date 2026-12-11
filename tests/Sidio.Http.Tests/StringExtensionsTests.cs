namespace Sidio.Http.Tests;

public sealed class StringExtensionsTests
{
    [Fact]
    public void ToUrl_ShouldReturnUrlInstance()
    {
        // Arrange
        const string UrlString = "https://example.com/path?query=1";

        // Act
        var url = UrlString.ToUrl();

        // Assert
        url.Should().NotBeNull();
        url.Value.Should().Be(UrlString);
    }
}