namespace Sidio.Http;

/// <summary>
/// Provides extension methods for the <see cref="string"/> class.
/// </summary>
public static class StringExtensions
{
    /// <summary>
    /// Converts a string to an <see cref="Url"/> instance.
    /// </summary>
    /// <param name="url">The string representation of the URL.</param>
    /// <returns>The <see cref="Url"/> instance.</returns>
    /// <exception cref="ArgumentNullException"></exception>
    public static Url ToUrl(this string url)
    {
        ArgumentNullException.ThrowIfNull(url);
        return Url.From(url);
    }
}