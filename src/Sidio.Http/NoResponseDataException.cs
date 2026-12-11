namespace Sidio.Http;

/// <summary>
/// Represents an exception that is thrown when an HTTP response does not contain any response data.
/// </summary>
public sealed class NoResponseDataException : Exception
{
    internal NoResponseDataException(IHttpRequest request) : base($"The HTTP response for the request to '{request.Url}' does not contain any response data.")
    {
        RequestUrl = request.Url?.Value;
    }

    /// <summary>
    /// Gets the URL of the HTTP request that resulted in this exception.
    /// </summary>
    public string? RequestUrl { get; }
}