namespace SilverBullet.Extras;

/// <summary>Reads a value from <paramref name="input"/> and consumes the matching text.</summary>
/// <typeparam name="T">The parsed type.</typeparam>
/// <param name="input">Line text; the matched prefix is removed on success.</param>
/// <returns>The parsed value.</returns>
public delegate T ParseRef<out T>(ref string input);

/// <summary>Applies an <see cref="ErrorPolicy"/> to any fallible operation.</summary>
public static class ErrorPolicyExtensions
{
    #region Methods
    /// <summary>Runs <paramref name="attempt"/> under <paramref name="policy"/>; works for any source of state.</summary>
    /// <typeparam name="T">The result type.</typeparam>
    /// <param name="policy">The failure handling to apply.</param>
    /// <param name="attempt">The operation. It must not rely on state that <paramref name="rollback"/> cannot restore.</param>
    /// <param name="rollback">Restores captured state after a failure that is ignored. May be null when there is no state.</param>
    /// <param name="current">Returned under <see cref="ErrorPolicy.Keep"/> when <paramref name="attempt"/> fails.</param>
    /// <param name="reset">Returned under <see cref="ErrorPolicy.Reset"/> when <paramref name="attempt"/> fails.</param>
    /// <param name="shouldHandle">Selects which exceptions count as failures. Null handles everything except <see cref="OperationCanceledException"/>.</param>
    /// <returns>The result of <paramref name="attempt"/>, or the value chosen by the policy on failure.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="attempt"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="policy"/> is not defined.</exception>
    public static T Run<T>(
        this ErrorPolicy policy,
        Func<T> attempt,
        Action? rollback,
        T current,
        T reset,
        Func<Exception, bool>? shouldHandle = null)
    {
        ThrowHelper.ThrowIfNull(attempt);

        switch (policy)
        {
            case ErrorPolicy.Throw:
                return attempt();

            case ErrorPolicy.Keep:
            case ErrorPolicy.Reset:
                try
                {
                    return attempt();
                }
                catch (Exception ex) when (IsHandled(ex, shouldHandle))
                {
                    // Why: a failed attempt must not leave partially consumed state behind.
                    rollback?.Invoke();
                    return policy == ErrorPolicy.Keep ? current : reset;
                }

            default:
                throw new ArgumentOutOfRangeException(nameof(policy), policy, "Unknown error policy.");
        }
    }

    /// <summary>Runs a <see cref="ParseRef{T}"/> over a string under <paramref name="policy"/>.</summary>
    /// <typeparam name="T">The parsed type.</typeparam>
    /// <param name="policy">The failure handling to apply.</param>
    /// <param name="input">Line text; updated only when the parse succeeds or the policy restores it.</param>
    /// <param name="parser">The parsing function.</param>
    /// <param name="current">Returned under <see cref="ErrorPolicy.Keep"/> when parsing fails.</param>
    /// <param name="reset">Returned under <see cref="ErrorPolicy.Reset"/> when parsing fails.</param>
    /// <param name="shouldHandle">Selects which exceptions count as failures. Null handles everything except <see cref="OperationCanceledException"/>.</param>
    /// <returns>The parsed value, or the value chosen by the policy on failure.</returns>
    public static T Run<T>(
        this ErrorPolicy policy,
        ref string input,
        ParseRef<T> parser,
        T current,
        T reset,
        Func<Exception, bool>? shouldHandle = null)
    {
        ThrowHelper.ThrowIfNull(parser);

        // Why: ref parameters cannot be captured by lambdas, so the text is copied into a local.
        var source = input;
        var local = source;
        var result = policy.Run(() => parser(ref local), () => local = source, current, reset, shouldHandle);
        input = local;
        return result;
    }

    /// <summary>Returns whether an exception counts as a handled failure.</summary>
    private static bool IsHandled(Exception ex, Func<Exception, bool>? shouldHandle) =>
        shouldHandle?.Invoke(ex) ?? ex is not OperationCanceledException;
    #endregion
}
