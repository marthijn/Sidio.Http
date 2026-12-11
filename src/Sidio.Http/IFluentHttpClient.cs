namespace Sidio.Http;

/// <summary>
/// Defines the contract for a fluent HTTP client wrapper.
/// </summary>
public interface IFluentHttpClient : IDisposable
{
    /// <summary>
    /// Gets the wrapped <see cref="HttpClient"/>.
    /// </summary>
    HttpClient HttpClient { get; }

    /// <summary>
    /// Sends the specified HTTP request asynchronously and returns the corresponding <see cref="HttpResponse"/>.
    /// </summary>
    /// <param name="request">The HTTP request to send.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the request.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    Task<HttpResponse> SendAsync(HttpRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Sends the current <see cref="IHttpRequest"/> instance asynchronously and returns the corresponding <see cref="HttpResponse"/>.
    /// </summary>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the request.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the <see cref="HttpResponse"/>.</returns>
    Task<HttpResponse> SendAsync(CancellationToken cancellationToken = default);
}
