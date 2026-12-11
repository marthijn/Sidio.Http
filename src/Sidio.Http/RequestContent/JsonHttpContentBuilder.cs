using System.Text;
using Sidio.Http.Serialization;

namespace Sidio.Http.RequestContent;

internal sealed class JsonHttpContentBuilder<T> : IHttpContentBuilder
{
    public required T Content { get; init; }

    public HttpContent ToHttpContent(IJsonSerializer jsonSerializer)
    {
        ArgumentNullException.ThrowIfNull(jsonSerializer);

        const string ApplicationJsonMediaType = "application/json";
        return new StringContent(jsonSerializer.Serialize(Content), Encoding.UTF8, ApplicationJsonMediaType);
    }
}