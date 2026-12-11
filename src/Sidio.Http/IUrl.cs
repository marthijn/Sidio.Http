namespace Sidio.Http;

/// <summary>
/// Defines the contract for a URL.
/// </summary>
public interface IUrl
{
    /// <summary>
    /// Gets the string representation of the URL.
    /// </summary>
    string Value { get; }

    /// <summary>
    /// Gets a value indicating whether the URL is absolute.
    /// </summary>
    bool IsAbsolute { get; }

    /// <summary>
    /// Converts the URL to a <see cref="Uri"/> instance.
    /// </summary>
    /// <returns>A <see cref="Uri"/> instance representing the URL.</returns>
    Uri ToUri();
}