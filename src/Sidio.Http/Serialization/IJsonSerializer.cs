using System.Diagnostics.CodeAnalysis;

namespace Sidio.Http.Serialization;

/// <summary>
/// Defines the contract for a JSON serializer.
/// </summary>
public interface IJsonSerializer
{
    /// <summary>
    /// Serializes an object to a JSON string.
    /// </summary>
    /// <param name="obj">The object to serialize.</param>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <returns>A JSON string representation of the object.</returns>
    public string Serialize<T>(T obj);

    /// <summary>
    /// Deserializes a JSON string to an object of type <typeparamref name="T"/>.
    /// </summary>
    /// <param name="json">The JSON string to deserialize.</param>
    /// <typeparam name="T">The type of the object.</typeparam>
    /// <returns>An object of type <typeparamref name="T"/>.</returns>
    public T? Deserialize<T>([StringSyntax(StringSyntaxAttribute.Json)] string json);
}