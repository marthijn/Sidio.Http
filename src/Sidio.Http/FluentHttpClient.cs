using Microsoft.Extensions.Logging;
using Sidio.Http.Serialization;

namespace Sidio.Http;

/// <summary>
/// Wraps an <see cref="HttpClient"/> with the Sidio HTTP fluent API.
/// </summary>
public sealed class FluentHttpClient : IFluentHttpClient
{
    private readonly IJsonSerializer _jsonSerializer;
    private readonly ILogger<FluentHttpClient> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="FluentHttpClient"/> class.
    /// </summary>
    /// <param name="httpClient">The managed HTTP client to wrap.</param>
    /// <param name="jsonSerializer">The JSON serializer instance to use for serializing and deserializing JSON content.</param>
    /// <param name="logger">The logger instance to use for logging.</param>
    internal FluentHttpClient(HttpClient httpClient, IJsonSerializer jsonSerializer, ILogger<FluentHttpClient> logger)
    {
        _jsonSerializer = jsonSerializer;
        _logger = logger;
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    /// <summary>
    /// Gets the wrapped <see cref="HttpClient"/>.
    /// </summary>
    public HttpClient HttpClient { get; }

    /// <summary>
    /// Gets the current <see cref="IHttpRequest"/> instance, if any.
    /// </summary>
    public IHttpRequest? Request { get; private set; }

    /// <summary>
    /// Sets the current <see cref="IHttpRequest"/> instance for the fluent client.
    /// </summary>
    /// <param name="request">The HTTP request to set.</param>
    /// <returns>The fluent HTTP client.</returns>
    /// <exception cref="ArgumentNullException"></exception>
    public FluentHttpClient WithRequest(IHttpRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        Request = request;
        return this;
    }

    /// <summary>
    /// Sets the base address of the wrapped <see cref="HttpClient"/>.
    /// </summary>
    /// <param name="baseUrl">An absolute base URL.</param>
    /// <returns>The fluent HTTP client.</returns>
    public FluentHttpClient WithBaseUrl(string baseUrl)
    {
        ArgumentException.ThrowIfNullOrEmpty(baseUrl);

        HttpClient.BaseAddress = new Uri(baseUrl, UriKind.Absolute);
        return this;
    }

    /// <summary>
    /// Sends the specified HTTP request asynchronously and returns the corresponding <see cref="HttpResponse"/>.
    /// </summary>
    /// <param name="request">The HTTP request to send.</param>
    /// <param name="cancellationToken">A cancellation token that can be used to cancel the request.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public Task<HttpResponse> SendAsync(HttpRequest request, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SendAsyncCore(request, cancellationToken);
    }

    /// <inheritdoc />
    public async Task<HttpResponse> SendAsync(CancellationToken cancellationToken = default)
    {
        if (Request is null)
        {
            throw new InvalidOperationException("No HTTP request has been set. Use WithRequest() to set a request before sending.");
        }

        return await SendAsyncCore(Request, cancellationToken).ConfigureAwait(false);
    }

    private async Task<HttpResponse> SendAsyncCore(IHttpRequest request, CancellationToken cancellationToken)
    {
        var requestUri = GetRequestUri(request);

        using var httpRequestMessage = new HttpRequestMessage(
            request.Method ?? throw new InvalidOperationException("Request method is not set."),
            requestUri);
        httpRequestMessage.Content = request.Content?.ToHttpContent(_jsonSerializer);

        foreach (var header in request.Headers.Headers)
        {
            httpRequestMessage.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }

        try
        {
            if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation(
                    "Sending HTTP request: {Method} {Url}",
                    request.Method,
                    requestUri);
            }

            using var responseMessage =
                await HttpClient.SendAsync(httpRequestMessage, cancellationToken).ConfigureAwait(false);
            var response = await HttpResponse.CreateAsync(request, responseMessage, _jsonSerializer, cancellationToken)
                .ConfigureAwait(false);

            if (_logger.IsEnabled(LogLevel.Trace))
            {
                _logger.LogTrace(
                    "HTTP response received: {Method} {Url} - Response: {StatusCode} {Content}",
                    request.Method,
                    requestUri,
                    response.StatusCode,
                    response.AsString());
            }
            else if (_logger.IsEnabled(LogLevel.Information))
            {
                _logger.LogInformation(
                    "HTTP response received: {Method} {Url} - Response: {StatusCode}",
                    request.Method,
                    requestUri,
                    response.StatusCode);
            }

            return response;
        }
        catch (HttpRequestException httpRequestException) when (HandleException(httpRequestException, requestUri, request.Method))
        {
            return HttpResponse.Create(request, httpRequestException);
        }
        // ReSharper disable once InconsistentNaming
        catch (HttpIOException httpIOException) when (HandleException(httpIOException, requestUri, request.Method))
        {
            return HttpResponse.Create(request, httpIOException);
        }
        catch (Exception ex) when (HandleException(ex, requestUri, request.Method))
        {
            throw;
        }
    }

    private bool HandleException(Exception ex, Uri requestUri, HttpMethod? method)
    {
        switch (ex)
        {
            case HttpRequestException httpRequestException:
                _logger.LogWarning(
                    httpRequestException,
                    "HTTP request exception: {Method} {Url} - Response: {StatusCode}",
                    method,
                    requestUri,
                    httpRequestException.StatusCode);

                return true;

            // ReSharper disable once InconsistentNaming
            case HttpIOException httpIOException:
                _logger.LogWarning(
                    httpIOException,
                    "HTTP IO exception: {Method} {Url}",
                    method,
                    requestUri);

                return true;
            default:
                _logger.LogError(
                    ex,
                    "Unexpected exception occurred while sending HTTP request: {Method} {Url}",
                    method,
                    requestUri);

                return false;
        }
    }

    private Uri GetRequestUri(IHttpRequest request)
    {
        if (request.Url is null)
        {
            throw new InvalidOperationException("No URL has been set for the request.");
        }

        if (request.Url.IsAbsolute)
        {
            if (HttpClient.BaseAddress is not null)
            {
                _logger.LogWarning("The request URL is absolute, but the HttpClient has a BaseAddress set, the BaseAddress will be ignored");
            }

            return request.Url.ToUri();
        }

        if (HttpClient.BaseAddress is null)
        {
            throw new InvalidOperationException("The request URL is relative, but the HttpClient does not have a BaseAddress set.");
        }

        return new Uri(HttpClient.BaseAddress, request.Url.ToUri());
    }

    /// <inheritdoc />
    public void Dispose()
    {
        HttpClient.Dispose();
    }
}