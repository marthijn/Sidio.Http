using System.Text;
using Sidio.Http.Serialization;

namespace Sidio.Http;

/// <summary>
/// Represents the data of an HTTP response, providing methods to access the response
/// content in various formats such as JSON, string, or byte array.
/// </summary>
internal sealed class HttpResponseData
{
    private readonly byte[] _data;
    private readonly IJsonSerializer _jsonSerializer;
    private readonly Encoding _encoding;
    private string? _stringData;

    public HttpResponseData(byte[] data, string? charSet, IJsonSerializer jsonSerializer)
    {
        _data = data;
        _jsonSerializer = jsonSerializer;
        _encoding = string.IsNullOrWhiteSpace(charSet)
            ? Encoding.UTF8
            : Encoding.GetEncoding(charSet.Trim('"'));
    }

    public T? AsJson<T>()
    {
        var stringData = AsString();
        return _jsonSerializer.Deserialize<T>(stringData);
    }

    public string AsString()
    {
        return _stringData ??= _encoding.GetString(_data);
    }

    public byte[] AsByteArray() => _data;
}