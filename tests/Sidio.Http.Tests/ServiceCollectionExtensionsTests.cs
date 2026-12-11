using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Sidio.Http.Serialization;

namespace Sidio.Http.Tests;

public sealed class ServiceCollectionExtensionsTests
{
    [Fact]
    public void AddFluentHttpClientFactory_ShouldAddServicesToServiceCollection()
    {
        // Arrange
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton(Mock.Of<IHttpClientFactory>());
        serviceCollection.AddSingleton(Mock.Of<ILoggerFactory>());

        // Act
        var result = serviceCollection.AddFluentHttpClientFactory();

        // Assert
        var serviceProvider = serviceCollection.BuildServiceProvider();
        var jsonSerializer = serviceProvider.GetService<IJsonSerializer>();
        var httpClientFactory = serviceProvider.GetService<IFluentHttpClientFactory>();

        jsonSerializer.Should().NotBeNull();
        httpClientFactory.Should().NotBeNull();
        result.Should().BeSameAs(serviceCollection);
    }

    [Fact]
    public void AddFluentHttpClientFactory_WithCustomJsonSerializer_ShouldAddServicesToServiceCollection()
    {
        // Arrange
        var serviceCollection = new ServiceCollection();
        serviceCollection.AddSingleton(Mock.Of<IHttpClientFactory>());
        serviceCollection.AddSingleton(Mock.Of<ILoggerFactory>());

        // Act
        var result = serviceCollection.AddFluentHttpClientFactory<CustomJsonSerializer>();

        // Assert
        var serviceProvider = serviceCollection.BuildServiceProvider();
        var jsonSerializer = serviceProvider.GetService<IJsonSerializer>();
        var httpClientFactory = serviceProvider.GetService<IFluentHttpClientFactory>();

        jsonSerializer.Should().NotBeNull();
        jsonSerializer.Should().BeOfType<CustomJsonSerializer>();
        httpClientFactory.Should().NotBeNull();
        result.Should().BeSameAs(serviceCollection);
    }

    private sealed class CustomJsonSerializer : IJsonSerializer
    {
        public string Serialize<T>(T obj)
        {
            throw new NotImplementedException();
        }

        public T Deserialize<T>(string json)
        {
            throw new NotImplementedException();
        }
    }
}
