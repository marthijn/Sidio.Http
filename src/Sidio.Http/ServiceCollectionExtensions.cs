using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Sidio.Http.Serialization;

namespace Sidio.Http;

/// <summary>
/// Provides dependency-injection registration helpers for <see cref="FluentHttpClient"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds the <see cref="FluentHttpClientFactory"/> and a default <see cref="IJsonSerializer"/> implementation to the service collection.
    /// The default serializer uses <see cref="System.Text.Json.JsonSerializer"/> with the <see cref="JsonSerializerDefaults.Web"/> options.
    /// </summary>
    /// <param name="serviceCollection">The service collection to add the services to.</param>
    /// <param name="options">Optional JSON serializer options.</param>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddFluentHttpClientFactory(this IServiceCollection serviceCollection, JsonSerializerOptions? options = null)
    {
        serviceCollection.AddHttpClient();
        serviceCollection.TryAddSingleton<IJsonSerializer>(x =>
            new SystemTextJsonSerializer(options ?? new JsonSerializerOptions(JsonSerializerDefaults.Web)));
        serviceCollection.TryAddSingleton<IFluentHttpClientFactory, FluentHttpClientFactory>();

        return serviceCollection;
    }

    /// <summary>
    /// Adds the <see cref="FluentHttpClientFactory"/> and a custom <see cref="IJsonSerializer"/> implementation to the service collection.
    /// </summary>
    /// <param name="serviceCollection">The service collection to add the services to.</param>
    /// <typeparam name="TJsonSerializer">The type of the custom JSON serializer.</typeparam>
    /// <returns>The updated service collection.</returns>
    public static IServiceCollection AddFluentHttpClientFactory<TJsonSerializer>(this IServiceCollection serviceCollection)
        where TJsonSerializer : class, IJsonSerializer
    {
        serviceCollection.AddHttpClient();
        serviceCollection.TryAddSingleton<IJsonSerializer, TJsonSerializer>();
        serviceCollection.TryAddSingleton<IFluentHttpClientFactory, FluentHttpClientFactory>();

        return serviceCollection;
    }
}