using Microsoft.Extensions.Logging;

namespace Sidio.Http;

/// <summary>
/// Defines a factory for creating instances of <see cref="FluentHttpClient"/>.
/// </summary>
public interface IFluentHttpClientFactory
{
    /// <summary>
    /// Creates a new instance of <see cref="FluentHttpClient"/> using the underlying <see cref="IHttpClientFactory"/> and <see cref="ILoggerFactory"/>.
    /// </summary>
    /// <returns>A new instance of <see cref="FluentHttpClient"/>.</returns>
    FluentHttpClient CreateClient();
}