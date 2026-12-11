using Sidio.Http.Serialization;

namespace Sidio.Http;

/// <summary>
/// Defines an interface for HTTP responses, providing access to the status code, request error, and success status.
/// </summary>
public interface IHttpResponse : IDisposable
{
    /// <summary>
    /// Gets the associated <see cref="IHttpRequest"/> instance that generated this response.
    /// </summary>
    IHttpRequest HttpRequest { get; }

    /// <summary>
    /// Gets the HTTP status code of the response.
    /// </summary>
    int? StatusCode { get; }

    /// <summary>
    /// Gets the HTTP request error, if any.
    /// </summary>
    HttpRequestError? HttpRequestError { get; }

    /// <summary>
    /// Gets a value indicating whether the HTTP response was successful (status code in the range 200-299).
    /// </summary>
    bool IsSuccessStatusCode { get; }

    /// <summary>
    /// Gets a value indicating whether the response has any data (content) associated with it.
    /// This property does not indicate whether the response is empty or not; it only indicates whether there is any response data available.
    /// </summary>
    bool HasResponseData { get; }

    /// <summary>
    /// Gets the response content as a JSON object of type <typeparamref name="T"/>.
    /// </summary>
    /// <remarks>When the response is empty or contains invalid JSON, the underlying <see cref="IJsonSerializer"/> may throw an exception.</remarks>
    /// <typeparam name="T">The type to deserialize the JSON content to.</typeparam>
    /// <returns>The deserialized JSON object of type <typeparamref name="T"/>. When the response is <c>null</c> and the type accepts null,
    /// a default of <typeparamref name="T"/> is returned.</returns>
    /// <exception cref="NoResponseDataException">Thrown when the response does not contain any data. Use <see cref="HasResponseData"/> to check for data before calling this method.</exception>
    T? AsJson<T>();

    /// <summary>
    /// Gets the response content as a string.
    /// </summary>
    /// <seealso cref="HasResponseData"/>
    /// <returns>The response content as a string.</returns>
    /// <exception cref="NoResponseDataException">Thrown when the response does not contain any data. Use <see cref="HasResponseData"/> to check for data before calling this method.</exception>
    string AsString();

    /// <summary>
    /// Gets the response content as a byte array.
    /// </summary>
    /// <seealso cref="HasResponseData"/>
    /// <returns>The response content as a byte array. When the response is empty, an empty array is returned.</returns>
    /// <exception cref="NoResponseDataException">Thrown when the response does not contain any data. Use <see cref="HasResponseData"/> to check for data before calling this method.</exception>
    byte[] AsByteArray();
}