using Sidio.Http.Serialization;

namespace Sidio.Http.RequestContent;

internal sealed class DefaultHttpContentBuilder : IHttpContentBuilder
{
    public required HttpContent HttpContent { get; init; }

    public HttpContent ToHttpContent(IJsonSerializer jsonSerializer) => HttpContent;
}