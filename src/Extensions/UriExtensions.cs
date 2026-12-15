namespace SilverBullet.Extras;

/// <summary>
/// Provides extension methods for the <see cref="Uri"/> class, allowing for easier manipulation and analysis of URIs.
/// </summary>
public static class UriExtensions
{
    #region Methods
    /// <summary>
    /// Removes the last segment from the specified absolute <see cref="Uri"/>, if it has at least two segments.
    /// The query and fragment, if any, are not included in the result.
    /// </summary>
    /// <param name="uri">The absolute <see cref="Uri"/> to trim.</param>
    /// <returns>A new <see cref="Uri"/> with the last segment removed, or the original <see cref="Uri"/> if it has less than two segments.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="uri"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if <paramref name="uri"/> is relative.</exception>
    public static Uri TrimLastSegment(this Uri uri)
    {
        ThrowHelper.ThrowIfNull(uri, nameof(uri));
        ThrowHelper.ThrowIfInvalidOperation(!uri.IsAbsoluteUri, "Cannot trim segments from a relative URI.");

        var segments = uri.Segments;
        if (segments.Length < 2)
            return uri;

        var path = uri.GetLeftPart(UriPartial.Path);
        var lastSegmentLength = segments[segments.Length - 1].Length;
        return new Uri(path.Substring(0, path.Length - lastSegmentLength), UriKind.Absolute);
    }

    /// <summary>
    /// Determines whether the end of the specified <see cref="Uri"/> matches the provided value.
    /// </summary>
    /// <param name="uri">The <see cref="Uri"/> to check.</param>
    /// <param name="value">The value to compare with the end of the <see cref="Uri"/>.</param>
    /// <returns>true if the end of the <see cref="Uri"/> matches the provided value; otherwise, false.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="uri"/> or <paramref name="value"/> is null.</exception>
    public static bool EndsWith(this Uri uri, string value)
    {
        ThrowHelper.ThrowIfNull(uri, nameof(uri));
        ThrowHelper.ThrowIfNull(value, nameof(value));

        var uriString = uri.ToString();
        return uriString.EndsWith(value, StringComparison.Ordinal);
    }

    /// <summary>
    /// Appends one or more segments to the specified absolute <see cref="Uri"/>.
    /// Redundant slashes at the join points are collapsed to one.
    /// </summary>
    /// <param name="uri">The absolute <see cref="Uri"/> to append to.</param>
    /// <param name="segments">The segments to append.</param>
    /// <returns>A new <see cref="Uri"/> with the appended segments.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="uri"/> or <paramref name="segments"/> is null, or if any segment is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if <paramref name="uri"/> is relative.</exception>
    public static Uri Append(this Uri uri, params string[] segments)
    {
        ThrowHelper.ThrowIfNull(uri, nameof(uri));
        ThrowHelper.ThrowIfNull(segments, nameof(segments));
        ThrowHelper.ThrowIfInvalidOperation(!uri.IsAbsoluteUri, "Cannot append segments to a relative URI.");

        var result = uri.AbsoluteUri;
        foreach (var segment in segments)
        {
            ThrowHelper.ThrowIfNull(segment, nameof(segments));
            result = $"{result.TrimEnd('/', '\\')}/{segment.TrimStart('/', '\\')}";
        }

        return new Uri(result, UriKind.Absolute);
    }

    /// <summary>
    /// Appends a <see cref="Uri"/> to the specified <see cref="Uri"/>.
    /// </summary>
    /// <param name="uri">The <see cref="Uri"/> to append to.</param>
    /// <param name="value">The <see cref="Uri"/> to append.</param>
    /// <returns>A new <see cref="Uri"/> with the appended <see cref="Uri"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="uri"/> or <paramref name="value"/> is null.</exception>
    public static Uri Append(this Uri uri, Uri value)
    {
        ThrowHelper.ThrowIfNull(uri, nameof(uri));
        ThrowHelper.ThrowIfNull(value, nameof(value));

        return new Uri($"{uri.ToString().TrimEnd('/', '\\')}/{value.ToString().TrimStart('/', '\\')}", UriKind.RelativeOrAbsolute);
    }

    /// <summary>
    /// Gets the parent directory of the specified absolute <see cref="Uri"/>.
    /// </summary>
    /// <param name="uri">The absolute <see cref="Uri"/> to get the parent directory of.</param>
    /// <returns>The parent directory of the <see cref="Uri"/>, or the original <see cref="Uri"/> if it has less than two segments.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="uri"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if <paramref name="uri"/> is relative.</exception>
    public static Uri GetParentDirectory(this Uri uri)
    {
        return uri.TrimLastSegment();
    }
    #endregion
}
