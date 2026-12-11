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
    private readonly string? _charSet;
    private readonly IJsonSerializer _jsonSerializer;

    public HttpResponseData(byte[] data, string? charSet, IJsonSerializer jsonSerializer)
    {
        _data = data;
        _charSet = charSet;
        _jsonSerializer = jsonSerializer;
    }

    public T? AsJson<T>()
    {
        var stringData = AsString();
        return _jsonSerializer.Deserialize<T>(stringData);
    }

    public string AsString()
    {
        var encoding = GetEncoding();
        return encoding.GetString(_data);
    }

    public byte[] AsByteArray() => _data;

    private Encoding GetEncoding()
    {
        return string.IsNullOrWhiteSpace(_charSet)
            ? Encoding.UTF8
            : Encoding.GetEncoding(_charSet.Trim('"'));
    }
}