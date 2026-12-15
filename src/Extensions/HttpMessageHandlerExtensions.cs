namespace SilverBullet.Extras;

/// <summary>
/// Extension methods for working with <see cref="HttpMessageHandler"/>.
/// </summary>
public static class HttpMessageHandlerExtensions
{
    #region Methods
    /// <summary>
    /// Retrieves the innermost <see cref="HttpMessageHandler"/> from a chain of DelegatingHandlers.
    /// </summary>
    /// <param name="self">The <see cref="HttpMessageHandler"/> to retrieve the innermost handler from.</param>
    /// <returns>The innermost <see cref="HttpMessageHandler"/> in the chain.</returns>
    public static HttpMessageHandler GetMostInnerHandler(this HttpMessageHandler self)
    {
        while (self is DelegatingHandler { InnerHandler: { } next }) self = next;
        return self;
    }
    #endregion
}
