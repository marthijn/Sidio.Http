using Microsoft.Extensions.Logging;
using Sidio.Http.Serialization;

namespace Sidio.Http;

/// <summary>
/// Represents a factory for creating instances of <see cref="FluentHttpClient"/>.
/// </summary>
internal sealed class FluentHttpClientFactory : IFluentHttpClientFactory
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IJsonSerializer _jsonSerializer;
    private readonly ILoggerFactory _loggerFactory;

    /// <summary>
    /// Initializes a new instance of the <see cref="FluentHttpClientFactory"/> class.
    /// </summary>
    /// <param name="httpClientFactory">The HTTP client factory to create <see cref="HttpClient"/> instances.</param>
    /// <param name="jsonSerializer">The JSON serializer instance to use for serializing and deserializing JSON content.</param>
    /// <param name="loggerFactory">The logger factory instance to create loggers.</param>
    public FluentHttpClientFactory(IHttpClientFactory httpClientFactory, IJsonSerializer jsonSerializer, ILoggerFactory loggerFactory)
    {
        _httpClientFactory = httpClientFactory;
        _jsonSerializer = jsonSerializer;
        _loggerFactory = loggerFactory;
    }

    /// <inheritdoc />
    public FluentHttpClient CreateClient()
    {
        var httpClient = _httpClientFactory.CreateClient();
        var logger = _loggerFactory.CreateLogger<FluentHttpClient>();
        return new FluentHttpClient(httpClient, _jsonSerializer, logger);
    }
}