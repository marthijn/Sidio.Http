using Microsoft.Extensions.Logging;
using Sidio.Http.Serialization;

namespace Sidio.Http.Tests;

public sealed class FluentHttpClientFactoryTests
{
    [Fact]
    public void CreateClient_ShouldReturnNewHttpClientInstance()
    {
        // Arrange
        var httpClientFactoryMock = new Mock<IHttpClientFactory>();
        var loggerFactoryMock = new Mock<ILoggerFactory>();

        httpClientFactoryMock.Setup(f => f.CreateClient(It.IsAny<string>()))
            .Returns(() => new HttpClient());
        loggerFactoryMock.Setup(f => f.CreateLogger(It.IsAny<string>()))
            .Returns(() => new Logger<FluentHttpClientFactory>(new LoggerFactory()));

        var factory = new FluentHttpClientFactory(httpClientFactoryMock.Object, new SystemTextJsonSerializer(), loggerFactoryMock.Object);

        // Act
        var httpClient1 = factory.CreateClient();
        var httpClient2 = factory.CreateClient();

        // Assert
        httpClient1.Should().NotBeNull();
        httpClient2.Should().NotBeNull();
        httpClient1.Should().NotBeSameAs(httpClient2);

        httpClientFactoryMock.Verify(f => f.CreateClient(It.IsAny<string>()), Times.Exactly(2));
        loggerFactoryMock.Verify(f => f.CreateLogger(It.IsAny<string>()), Times.Exactly(2));
    }
}