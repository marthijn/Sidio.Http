using System.Diagnostics.CodeAnalysis;
using System.Text.Json;

namespace Sidio.Http.Serialization;

internal sealed class SystemTextJsonSerializer : IJsonSerializer
{
    public SystemTextJsonSerializer(JsonSerializerOptions? options = null)
    {
        Options = options ?? new JsonSerializerOptions(JsonSerializerDefaults.Web);
    }

    internal JsonSerializerOptions Options { get; }

    /// <inheritdoc />
    public string Serialize<T>(T obj)
    {
        return JsonSerializer.Serialize(obj, Options);
    }

    /// <inheritdoc />
    public T? Deserialize<T>([StringSyntax(StringSyntaxAttribute.Json)] string json)
    {
        return JsonSerializer.Deserialize<T>(json, Options);
    }
}