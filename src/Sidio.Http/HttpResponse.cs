using System.Diagnostics.CodeAnalysis;
using Sidio.Http.Serialization;

namespace Sidio.Http;

/// <summary>
/// Represents an HTTP response with status code, content, and headers.
/// </summary>
public sealed class HttpResponse : IHttpResponse
{
    private readonly HttpResponseData? _responseData;

    private HttpResponse(IHttpRequest httpRequest, HttpResponseMessage httpResponseMessage, HttpResponseData httpResponseData)
    {
        HttpRequest = httpRequest ?? throw new ArgumentNullException(nameof(httpRequest));
        HttpResponseMessage = httpResponseMessage ?? throw new ArgumentNullException(nameof(httpResponseMessage));
        _responseData = httpResponseData ?? throw new ArgumentNullException(nameof(httpResponseData));
        StatusCode = (int)HttpResponseMessage.StatusCode;
    }

    private HttpResponse(IHttpRequest httpRequest, HttpRequestError httpRequestError, int? statusCode)
    {
        HttpRequest = httpRequest ?? throw new ArgumentNullException(nameof(httpRequest));
        HttpRequestError = httpRequestError;
        StatusCode = statusCode;
    }

    /// <inheritdoc />
    public IHttpRequest HttpRequest { get; }

    /// <inheritdoc />
    public int? StatusCode { get; }

    /// <inheritdoc />
    public HttpRequestError? HttpRequestError { get; }

    /// <inheritdoc />
    public bool IsSuccessStatusCode => StatusCode is >= 200 and <= 299;

    /// <inheritdoc />
    [MemberNotNullWhen(true, nameof(_responseData))]
    public bool HasResponseData => _responseData != null;

    /// <summary>
    /// Gets the underlying <see cref="HttpResponseMessage"/> instance.
    /// </summary>
    private HttpResponseMessage? HttpResponseMessage { get; }

    /// <inheritdoc />
    public T? AsJson<T>() => !HasResponseData ? throw new NoResponseDataException(HttpRequest) : _responseData.AsJson<T>();

    /// <inheritdoc />
    public string AsString() => !HasResponseData ? throw new NoResponseDataException(HttpRequest) : _responseData.AsString();

    /// <inheritdoc />
    public byte[] AsByteArray() => !HasResponseData ? throw new NoResponseDataException(HttpRequest) : _responseData.AsByteArray();

    /// <inheritdoc />
    public void Dispose()
    {
        HttpResponseMessage?.Dispose();
    }

    internal static async Task<HttpResponse> CreateAsync(
        IHttpRequest httpRequest,
        HttpResponseMessage httpResponseMessage,
        IJsonSerializer jsonSerializer,
        CancellationToken cancellationToken)
    {
        var charSet = httpResponseMessage.Content.Headers.ContentType?.CharSet;
        var content = await httpResponseMessage.Content.ReadAsByteArrayAsync(cancellationToken).ConfigureAwait(false);
        return new HttpResponse(httpRequest, httpResponseMessage, new HttpResponseData(content, charSet, jsonSerializer));
    }

    internal static HttpResponse Create(
        IHttpRequest httpRequest,
        HttpRequestException httpRequestException)
    {
        return new HttpResponse(httpRequest, httpRequestException.HttpRequestError, (int?)httpRequestException.StatusCode);
    }

    // ReSharper disable once InconsistentNaming
    internal static HttpResponse Create(
        IHttpRequest httpRequest,
        HttpIOException httpIOException)
    {
        return new HttpResponse(httpRequest, httpIOException.HttpRequestError, null);
    }
}