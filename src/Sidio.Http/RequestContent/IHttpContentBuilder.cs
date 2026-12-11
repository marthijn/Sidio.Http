using Sidio.Http.Serialization;

namespace Sidio.Http.RequestContent;

/// <summary>
/// Defines a contract for building <see cref="HttpContent"/> instances.
/// </summary>
public interface IHttpContentBuilder
{
    /// <summary>
    /// Builds the <see cref="HttpContent"/> instance using the provided <see cref="IJsonSerializer"/>.
    /// </summary>
    /// <param name="jsonSerializer">The JSON serializer to use for serializing the content.</param>
    /// <returns>The built <see cref="HttpContent"/> instance.</returns>
    HttpContent ToHttpContent(IJsonSerializer jsonSerializer);
}