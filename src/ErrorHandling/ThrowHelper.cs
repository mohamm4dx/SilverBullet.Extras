using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace SilverBullet.Extras;

/// <summary>Creates and throws common exceptions with standard messages.</summary>
#if NET6_0_OR_GREATER
[StackTraceHidden]
#endif
public static class ThrowHelper
{
    #region Methods
    // --- Custom exception constructors ---

    /// <summary>Throws <typeparamref name="TException"/> with the message when the condition is true.</summary>
    /// <typeparam name="TException">The exception type to throw. Must have a public constructor that accepts a single string.</typeparam>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The message passed to the exception constructor.</param>
    [DebuggerHidden]
    public static void ThrowIf<
#if NET5_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
        TException>([DoesNotReturnIf(true)] bool condition, string message) where TException : Exception
    {
        if (condition) throw CreateAndGet<TException>([message]);
    }

    /// <summary>Throws <typeparamref name="TException"/> built from the arguments when the condition is true.</summary>
    /// <typeparam name="TException">The exception type to throw. Must have a public constructor matching <paramref name="args"/>.</typeparam>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="args">The arguments passed to the exception constructor.</param>
    [DebuggerHidden]
    public static void ThrowIf<
#if NET5_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
        TException>([DoesNotReturnIf(true)] bool condition, params object?[] args) where TException : Exception
    {
        if (condition) throw CreateAndGet<TException>(args);
    }

    /// <summary>Always throws <typeparamref name="TException"/> with the message.</summary>
    /// <typeparam name="TException">The exception type to throw. Must have a public constructor that accepts a single string.</typeparam>
    /// <param name="message">The message passed to the exception constructor.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void Throw<
#if NET5_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
        TException>(string message) where TException : Exception
        => throw CreateAndGet<TException>([message]);

    /// <summary>Always throws <typeparamref name="TException"/> built from the arguments.</summary>
    /// <typeparam name="TException">The exception type to throw. Must have a public constructor matching <paramref name="args"/>.</typeparam>
    /// <param name="args">The arguments passed to the exception constructor.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void Throw<
#if NET5_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
        TException>(params object?[] args) where TException : Exception
        => throw CreateAndGet<TException>(args);

    // --- Conditions and operation state ---

    /// <summary>Throws <see cref="InvalidOperationException"/> when the condition is false.</summary>
    /// <param name="condition">When false, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfFalse([DoesNotReturnIf(false)] bool condition, string message = "Expected the condition to be true.", Exception? innerException = null)
    {
        if (!condition) ThrowInvalidOperation(message, innerException);
    }

    /// <summary>Throws <see cref="InvalidOperationException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfInvalidOperation([DoesNotReturnIf(true)] bool condition, string message = "The operation is not valid in the current state.", Exception? innerException = null)
    {
        if (condition) ThrowInvalidOperation(message, innerException);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="paramName">The name of the invalid parameter, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfInvalidArgument([DoesNotReturnIf(true)] bool condition, string message, string? paramName = null, Exception? innerException = null)
    {
        if (condition) throw new ArgumentException(message, paramName, innerException);
    }

    /// <summary>Throws <see cref="NotSupportedException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfNotSupported([DoesNotReturnIf(true)] bool condition, string message, Exception? innerException = null)
    {
        if (condition) ThrowNotSupported(message, innerException);
    }

    /// <summary>Throws <see cref="FormatException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfInvalidFormat([DoesNotReturnIf(true)] bool condition, string message, Exception? innerException = null)
    {
        if (condition) ThrowInvalidFormat(message, innerException);
    }

    /// <summary>Throws <see cref="InvalidCastException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    [DebuggerHidden]
    public static void ThrowIfInvalidCast([DoesNotReturnIf(true)] bool condition, string message)
    {
        if (condition) throw new InvalidCastException(message);
    }

    /// <summary>Throws <see cref="InvalidDataException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    [DebuggerHidden]
    public static void ThrowIfInvalidData([DoesNotReturnIf(true)] bool condition, string message)
    {
        if (condition) throw new InvalidDataException(message);
    }

    /// <summary>Throws <see cref="CryptographicException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfCryptographic([DoesNotReturnIf(true)] bool condition, string message, Exception? innerException = null)
    {
        if (condition) ThrowCryptographic(message, innerException);
    }

    /// <summary>
    /// Throws <see cref="UnauthorizedAccessException"/> when <paramref name="isUnauthorized"/> is true.
    /// The parameter means "is unauthorized", not "is authorized".
    /// </summary>
    /// <param name="isUnauthorized">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfUnauthorized([DoesNotReturnIf(true)] bool isUnauthorized, string message = "Access to the requested resource is denied for security reasons.", Exception? innerException = null)
    {
        if (isUnauthorized) throw new UnauthorizedAccessException(message, innerException);
    }

    /// <summary>Throws <see cref="ObjectDisposedException"/> when the disposed flag is true.</summary>
    /// <param name="disposed">The disposed state of the object.</param>
    /// <param name="paramName">The name of the object, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfDisposed([DoesNotReturnIf(true)] bool disposed, string? paramName = null)
    {
        if (disposed) throw new ObjectDisposedException(paramName);
    }

    /// <summary>Throws <see cref="FileNotFoundException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfFileNotFound([DoesNotReturnIf(true)] bool condition, string message, Exception? innerException = null)
    {
        if (condition) throw new FileNotFoundException(message, innerException);
    }

    /// <summary>Throws <see cref="DirectoryNotFoundException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfDirectoryNotFound([DoesNotReturnIf(true)] bool condition, string message, Exception? innerException = null)
    {
        if (condition) throw new DirectoryNotFoundException(message, innerException);
    }

    /// <summary>Throws <see cref="EndOfStreamException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfEndOfStream([DoesNotReturnIf(true)] bool condition, string message, Exception? innerException = null)
    {
        if (condition) throw new EndOfStreamException(message, innerException);
    }

    /// <summary>Throws <see cref="TimeoutException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfTimeout([DoesNotReturnIf(true)] bool condition, string message, Exception? innerException = null)
    {
        if (condition) throw new TimeoutException(message, innerException);
    }

    /// <summary>Throws <see cref="OverflowException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfOverflow([DoesNotReturnIf(true)] bool condition, string message, Exception? innerException = null)
    {
        if (condition) throw new OverflowException(message, innerException);
    }

    /// <summary>Throws <see cref="KeyNotFoundException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfKeyNotFound([DoesNotReturnIf(true)] bool condition, string message, Exception? innerException = null)
    {
        if (condition) throw new KeyNotFoundException(message, innerException);
    }

    /// <summary>Throws <see cref="PlatformNotSupportedException"/> when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfPlatformNotSupported([DoesNotReturnIf(true)] bool condition, string message, Exception? innerException = null)
    {
        if (condition) throw new PlatformNotSupportedException(message, innerException);
    }

    // --- Arguments and collections ---

    /// <summary>Throws <see cref="ArgumentNullException"/> when the argument is null.</summary>
    /// <param name="argument">The value to check.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfNull([NotNull] object? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
    {
        if (argument is null) ThrowArgumentNull(paramName);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the string is null or whitespace.</summary>
    /// <param name="argument">The string to check.</param>
    /// <param name="message">The message format. {0} is replaced with <paramref name="paramName"/>.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfNullOrWhiteSpace([NotNull] string? argument,
#if NET7_0_OR_GREATER
        [StringSyntax(StringSyntaxAttribute.CompositeFormat)]
#endif
        string message = "Parameter {0} cannot be null or whitespace.", [CallerArgumentExpression(nameof(argument))] string? paramName = null, Exception? innerException = null)
    {
        if (string.IsNullOrWhiteSpace(argument))
            throw new ArgumentException(string.Format(message, paramName), paramName, innerException);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the string is null or empty.</summary>
    /// <param name="value">The string to check.</param>
    /// <param name="message">The message format. {0} is replaced with <paramref name="paramName"/>.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfNullOrEmpty([NotNull] string? value,
#if NET7_0_OR_GREATER
        [StringSyntax(StringSyntaxAttribute.CompositeFormat)]
#endif
        string message = "Parameter {0} cannot be null or empty.", [CallerArgumentExpression(nameof(value))] string? paramName = null, Exception? innerException = null)
    {
        if (string.IsNullOrEmpty(value))
            throw new ArgumentException(string.Format(message, paramName), paramName, innerException);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the collection is null or has no items.</summary>
    /// <typeparam name="T">The element type of the collection.</typeparam>
    /// <param name="collection">The collection to check.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfNullOrEmpty<T>([NotNull] IEnumerable<T>? collection, [CallerArgumentExpression(nameof(collection))] string? paramName = null, Exception? innerException = null)
    {
        if (collection is null || !collection.Any())
            throw new ArgumentException($"Parameter {paramName} cannot be null or empty.", paramName, innerException);
    }

    /// <summary>Throws <see cref="ArgumentNullException"/> when the collection is null, or <see cref="ArgumentException"/> when it is empty.</summary>
    /// <typeparam name="T">The element type of the collection.</typeparam>
    /// <param name="collection">The collection to check.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfEmpty<T>([NotNull] ICollection<T>? collection, [CallerArgumentExpression(nameof(collection))] string? paramName = null)
    {
        if (collection is null) throw new ArgumentNullException(paramName);
        if (collection.Count == 0) throw new ArgumentException($"Parameter {paramName} cannot be empty.", paramName);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the value is the default of the struct.</summary>
    /// <typeparam name="T">The struct type to check.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfDefault<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null, Exception? innerException = null) where T : struct
    {
        if (EqualityComparer<T>.Default.Equals(value, default))
            throw new ArgumentException($"Parameter {paramName} cannot be the default value.", paramName, innerException);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the value equals the invalid value.</summary>
    /// <typeparam name="T">The type of the values to compare.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="invalidValue">The value that is not allowed.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfEquals<T>(T value, T invalidValue, string message = "Value matches a disallowed value.", [CallerArgumentExpression(nameof(value))] string? paramName = null, Exception? innerException = null)
    {
        if (EqualityComparer<T>.Default.Equals(value, invalidValue))
            throw new ArgumentException(message, paramName, innerException);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the value does not equal the expected value.</summary>
    /// <typeparam name="T">The type of the values to compare.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="expected">The required value.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfNotEqual<T>(T value, T expected, string message = "Value does not match the expected value.", [CallerArgumentExpression(nameof(value))] string? paramName = null, Exception? innerException = null)
    {
        if (!EqualityComparer<T>.Default.Equals(value, expected))
            throw new ArgumentException(message, paramName, innerException);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the value starts with the given prefix (ordinal comparison).</summary>
    /// <param name="value">The string to check.</param>
    /// <param name="startValue">The prefix that is not allowed.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfStartsWith(string? value, string startValue, [CallerArgumentExpression(nameof(value))] string? paramName = null, Exception? innerException = null)
    {
        if (value != null && value.StartsWith(startValue, StringComparison.Ordinal))
            throw new ArgumentException($"Parameter {paramName} cannot start with {startValue}.", paramName, innerException);
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> when the value is not in the valid values.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="validValues">The allowed values.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    /// <param name="message">An optional custom message.</param>
    [DebuggerHidden]
    public static void ThrowIfNotOneOf<T>(T value, IEnumerable<T> validValues, [CallerArgumentExpression(nameof(value))] string? paramName = null, string? message = null)
    {
        ThrowIfNull(validValues);
        if (!validValues.Contains(value))
            throw new ArgumentOutOfRangeException(paramName, value, message ?? "Value must be one of the allowed values.");
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the length is greater than the maximum.</summary>
    /// <param name="length">The length to check.</param>
    /// <param name="maxLength">The maximum allowed length.</param>
    /// <param name="message">The message format. {0} is the parameter name, {1} is maxLength.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfLongerThan(int length, int maxLength,
#if NET7_0_OR_GREATER
        [StringSyntax(StringSyntaxAttribute.CompositeFormat)]
#endif
        string message = "Parameter {0} must be no more than {1} characters long.", [CallerArgumentExpression(nameof(length))] string? paramName = null, Exception? innerException = null)
    {
        if (length > maxLength)
            throw new ArgumentException(string.Format(message, paramName, maxLength), paramName, innerException);
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> when offset and count do not fit in the array.</summary>
    /// <param name="value">The array to check.</param>
    /// <param name="offset">The starting index.</param>
    /// <param name="count">The number of elements.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfBoundsInvalid([NotNull] Array? value, int offset, int count, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ThrowIfNull(value, paramName);
        if (offset < 0 || count < 0 || count > value.Length - offset)
            throw new ArgumentOutOfRangeException(paramName,
                $"Range [{offset}, {(long)offset + count}) is outside array bounds [0, {value.Length}).");
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> when the array length is outside [minimum, maximum].</summary>
    /// <param name="value">The array to check.</param>
    /// <param name="minimum">The inclusive minimum length.</param>
    /// <param name="maximum">The inclusive maximum length.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfLengthInvalid([NotNull] Array? value, int minimum, int maximum, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ThrowIfNull(value, paramName);
        if (value.Length < minimum || value.Length > maximum)
            throw new ArgumentOutOfRangeException(paramName, value.Length, $"Length must be in the range [{minimum}, {maximum}].");
    }

    // --- Numeric limits and ranges ---

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> for values outside [min, max] or unordered floating-point operands.</summary>
    /// <typeparam name="T">The comparable type. Bounds and value are compared without conversion to double.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="min">The inclusive lower bound.</param>
    /// <param name="max">The inclusive upper bound.</param>
    /// <param name="message">The message format. {0} is the parameter name, {1} is min, {2} is max.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfOutOfRange<T>(T value, T min, T max,
#if NET7_0_OR_GREATER
        [StringSyntax(StringSyntaxAttribute.CompositeFormat)]
#endif
        string message = "Parameter {0} must be between {1} and {2}.",
        [CallerArgumentExpression(nameof(value))] string? paramName = null) where T : IComparable<T>
    {
        var comparer = Comparer<T>.Default;
        if (IsUnordered(value) || IsUnordered(min) || IsUnordered(max) ||
            comparer.Compare(value, min) < 0 || comparer.Compare(value, max) > 0)
            throw new ArgumentOutOfRangeException(paramName, value, string.Format(message, paramName, min, max));
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> with the message when the condition is true.</summary>
    /// <param name="condition">When true, the exception is thrown.</param>
    /// <param name="message">The exception message.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfOutOfRange([DoesNotReturnIf(true)] bool condition, string message, string? paramName = null)
    {
        if (condition) throw new ArgumentOutOfRangeException(paramName, message);
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if the value is negative.</summary>
    /// <param name="value">The number to check.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfNegative(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value < 0) ThrowRangeError(value, paramName, "Value cannot be negative.");
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if the value is negative or zero.</summary>
    /// <param name="value">The number to check.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfNegativeOrZero(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value <= 0) ThrowRangeError(value, paramName, "Value cannot be negative or zero.");
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if the value is zero.</summary>
    /// <param name="value">The number to check.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfZero(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (value == 0) ThrowRangeError(value, paramName, "Value cannot be zero.");
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if the value is NaN.</summary>
    /// <param name="value">The number to check.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfNaN(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (double.IsNaN(value)) ThrowRangeError(value, paramName, "Value cannot be NaN.");
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if the value is infinite.</summary>
    /// <param name="value">The number to check.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfInfinity(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (double.IsInfinity(value)) ThrowRangeError(value, paramName, "Value cannot be infinite.");
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if the value is non-finite.</summary>
    /// <param name="value">The number to check.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfNotFinite(double value, [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        if (!double.IsFinite(value)) ThrowRangeError(value, paramName, "Value cannot be non-finite.");
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if the value is less than the limit.</summary>
    /// <typeparam name="T">The type whose comparison order determines the result.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="limit">The comparison limit.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfLessThan<T>(T value, T limit, [CallerArgumentExpression(nameof(value))] string? paramName = null) where T : IComparable<T>
    {
        if (Comparer<T>.Default.Compare(value, limit) < 0)
            throw new ArgumentOutOfRangeException(paramName, value, $"Value cannot be less than {limit}.");
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if the value is less than or equal to the limit.</summary>
    /// <typeparam name="T">The type whose comparison order determines the result.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="limit">The comparison limit.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfLessThanOrEqual<T>(T value, T limit, [CallerArgumentExpression(nameof(value))] string? paramName = null) where T : IComparable<T>
    {
        if (Comparer<T>.Default.Compare(value, limit) <= 0)
            throw new ArgumentOutOfRangeException(paramName, value, $"Value cannot be less than or equal to {limit}.");
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if the value is greater than the limit.</summary>
    /// <typeparam name="T">The type whose comparison order determines the result.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="limit">The comparison limit.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfGreaterThan<T>(T value, T limit, [CallerArgumentExpression(nameof(value))] string? paramName = null) where T : IComparable<T>
    {
        if (Comparer<T>.Default.Compare(value, limit) > 0)
            throw new ArgumentOutOfRangeException(paramName, value, $"Value cannot be greater than {limit}.");
    }

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> if the value is greater than or equal to the limit.</summary>
    /// <typeparam name="T">The type whose comparison order determines the result.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="limit">The comparison limit.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfGreaterThanOrEqual<T>(T value, T limit, [CallerArgumentExpression(nameof(value))] string? paramName = null) where T : IComparable<T>
    {
        if (Comparer<T>.Default.Compare(value, limit) >= 0)
            throw new ArgumentOutOfRangeException(paramName, value, $"Value cannot be greater than or equal to {limit}.");
    }

    // --- Domain validation ---

    /// <summary>Throws <see cref="ArgumentOutOfRangeException"/> when the port is outside the valid IP port range.</summary>
    /// <param name="port">The port number to check.</param>
    /// <param name="paramName">The argument name, inferred when omitted.</param>
    [DebuggerHidden]
    public static void ThrowIfInvalidPort(int port, [CallerArgumentExpression(nameof(port))] string? paramName = null)
    {
        if (port < IPEndPoint.MinPort || port > IPEndPoint.MaxPort)
            throw new ArgumentOutOfRangeException(paramName, port, $"Port must be between {IPEndPoint.MinPort} and {IPEndPoint.MaxPort}.");
    }

    /// <summary>
    /// Throws <see cref="ArgumentException"/> when the value is not defined in the enum.
    /// For flags enums, every set bit must belong to a defined member.
    /// </summary>
    /// <typeparam name="T">The enum type.</typeparam>
    /// <param name="value">The value to check.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfInvalidEnum<T>(T value, [CallerArgumentExpression(nameof(value))] string? paramName = null) where T : struct, Enum
    {
        bool valid;
        if (typeof(T).IsDefined(typeof(FlagsAttribute), inherit: false))
        {
            bool unsigned = Enum.GetUnderlyingType(typeof(T)) == typeof(ulong);
            ulong Bits(T item) => unsigned ? Convert.ToUInt64(item) : unchecked((ulong)Convert.ToInt64(item));
            ulong bits = Bits(value);
            ulong allDefined = 0;
            foreach (T member in Enum.GetValues(typeof(T)))
                allDefined |= Bits(member);
            valid = (bits & ~allDefined) == 0;
        }
        else
        {
            valid = Enum.IsDefined(typeof(T), value);
        }

        if (!valid)
            throw new ArgumentException($"Invalid enum value: {value}.", paramName);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the string is not a well-formed absolute URI.</summary>
    /// <param name="uri">The string to check.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfInvalidUri([NotNull] string? uri, [CallerArgumentExpression(nameof(uri))] string? paramName = null)
    {
        if (uri is null || !Uri.IsWellFormedUriString(uri, UriKind.Absolute))
            throw new ArgumentException($"Invalid URI: {uri}.", paramName);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the string is not a valid IP address.</summary>
    /// <param name="ipAddress">The string to check.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfInvalidIpAddress([NotNull] string? ipAddress, [CallerArgumentExpression(nameof(ipAddress))] string? paramName = null)
    {
        if (ipAddress is null || !IPAddress.TryParse(ipAddress, out _))
            throw new ArgumentException($"Invalid IP address: {ipAddress}.", paramName);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the GUID is <see cref="Guid.Empty"/>.</summary>
    /// <param name="guid">The GUID to check.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfInvalidGuid(Guid guid, [CallerArgumentExpression(nameof(guid))] string? paramName = null)
    {
        if (guid == Guid.Empty) throw new ArgumentException($"Invalid GUID: {guid}.", paramName);
    }

    /// <summary>Throws <see cref="ArgumentException"/> when the date is earlier than the reference time.</summary>
    /// <param name="dateTime">The date to check.</param>
    /// <param name="paramName">The name of the parameter being checked, or null.</param>
    /// <param name="now">The reference time. Defaults to <see cref="DateTime.Now"/> when null.</param>
    [DebuggerHidden]
    public static void ThrowIfDateTimeIsPast(DateTime dateTime, [CallerArgumentExpression(nameof(dateTime))] string? paramName = null, DateTime? now = null)
    {
        DateTime reference = now ?? DateTime.Now;
        if (dateTime < reference)
            throw new ArgumentException($"DateTime cannot be in the past: {dateTime}.", paramName);
    }

    // --- File system ---

    /// <summary>Throws <see cref="FileNotFoundException"/> when the file does not exist, or <see cref="ArgumentNullException"/> when it is null.</summary>
    /// <param name="file">The file to check.</param>
    /// <param name="message">The exception message used when the file does not exist.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DebuggerHidden]
    public static void ThrowIfFileNotFound([NotNull] FileInfo? file, string message, Exception? innerException = null)
    {
        if (file is null) throw new ArgumentNullException(nameof(file), "File cannot be null.");
        if (!file.Exists) throw new FileNotFoundException(message, file.FullName, innerException);
    }

    /// <summary>Throws <see cref="UnauthorizedAccessException"/> when the path resolves outside the current working directory.</summary>
    /// <remarks>Lexical comparison only. Does not resolve symlinks or enforce access control.</remarks>
    /// <param name="path">The path to check.</param>
    [DebuggerHidden]
    public static void ThrowIfOutsideCurrentDirectory(this string path)
    {
        ThrowIfNull(path);
        string current = Directory.GetCurrentDirectory();
        string absolute = Path.GetFullPath(path, current);
        if (absolute.Length > Path.GetPathRoot(absolute)!.Length)
            absolute = absolute.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        var comparison = Path.DirectorySeparatorChar == '\\' ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!absolute.Equals(current, comparison) && !absolute.IsSubPathOf(current))
            throw new UnauthorizedAccessException($"Path is outside the current working directory: {path}");
    }

    /// <summary>Throws when the file is null or resolves outside the current working directory.</summary>
    /// <param name="fileInfo">The file to check.</param>
    [DebuggerHidden]
    public static void ThrowIfOutsideCurrentDirectory(this FileInfo fileInfo)
    {
        ThrowIfNull(fileInfo, nameof(fileInfo));
        fileInfo.FullName.ThrowIfOutsideCurrentDirectory();
    }

    // --- Unconditional throws ---

    /// <summary>Always throws <see cref="ArgumentNullException"/>.</summary>
    /// <param name="paramName">The name of the null parameter, or null.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowArgumentNull(string? paramName)
        => throw new ArgumentNullException(paramName);

    /// <summary>Always throws <see cref="ArgumentException"/> built from a formatted message.</summary>
    /// <param name="message">The message format.</param>
    /// <param name="paramName">The name of the parameter, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    /// <param name="args">Values for the message format. The message is used as-is when empty.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowArgument(string message, string? paramName = null, Exception? innerException = null, params object[] args)
    {
        throw Argument(message, paramName, innerException, args);
    }

    /// <summary>Always throws <see cref="ArgumentOutOfRangeException"/> built from a formatted message.</summary>
    /// <param name="message">The message format.</param>
    /// <param name="paramName">The name of the parameter, or null.</param>
    /// <param name="args">Values for the message format. The message is used as-is when empty.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowArgumentOutOfRange(string message, string? paramName, params object[] args)
    {
        throw ArgumentOutOfRange(message, paramName, args);
    }

    /// <summary>Always throws <see cref="InvalidOperationException"/>.</summary>
    /// <param name="message">The exception message, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowInvalidOperation(string? message = null, Exception? innerException = null)
        => throw InvalidOperation(message, innerException);

    /// <summary>Always throws <see cref="OperationCanceledException"/>.</summary>
    /// <param name="message">The exception message, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowOperationCanceled(string? message = null, Exception? innerException = null)
        => throw new OperationCanceledException(message, innerException);

    /// <summary>Always throws <see cref="NotSupportedException"/>.</summary>
    /// <param name="message">The exception message, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowNotSupported(string? message = null, Exception? innerException = null)
        => throw NotSupported(message, innerException);

    /// <summary>Always throws <see cref="InvalidCastException"/>.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowInvalidCast(string message, Exception? innerException = null)
        => throw InvalidCast(message, innerException);

    /// <summary>Always throws <see cref="InvalidDataException"/>.</summary>
    /// <param name="message">The exception message.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowInvalidData(string message)
        => throw new InvalidDataException(message);

    /// <summary>Always throws <see cref="FormatException"/>.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowInvalidFormat(string message, Exception? innerException = null)
        => throw new FormatException(message, innerException);

    /// <summary>Always throws <see cref="NotImplementedException"/> for the named method.</summary>
    /// <param name="method">The name of the method that is not implemented.</param>
    /// <param name="parameterType">The parameter type list of the method, as text.</param>
    /// <param name="type">The type that declares the method.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowNotImplemented(string method, string parameterType, Type type)
        => throw NotImplemented(method, parameterType, type);

    /// <summary>Always throws <see cref="CryptographicException"/>.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    [DoesNotReturn]
    [DebuggerHidden]
    public static void ThrowCryptographic(string message, Exception? innerException = null)
        => throw new CryptographicException(message, innerException);

    // --- Exception factories ---

    /// <summary>Creates a <see cref="NullReferenceException"/> without throwing it.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    /// <returns>The new exception.</returns>
    [DebuggerHidden]
    public static NullReferenceException NullReference(string message, Exception? innerException = null)
        => new NullReferenceException(message, innerException);

    /// <summary>Creates a <see cref="NotImplementedException"/> without throwing it.</summary>
    /// <param name="method">The name of the method that is not implemented.</param>
    /// <param name="parameterType">The parameter type list of the method, as text.</param>
    /// <param name="type">The type that declares the method.</param>
    /// <returns>The new exception.</returns>
    [DebuggerHidden]
    public static NotImplementedException NotImplemented(string method, string parameterType, Type type)
        => new NotImplementedException($"Method \"{method}\"({parameterType}) of {type.Name} isn't implemented");

    /// <summary>Creates an <see cref="InvalidOperationException"/> without throwing it.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    /// <returns>The new exception.</returns>
    [DebuggerHidden]
    public static InvalidOperationException InvalidOperation(string? message, Exception? innerException = null)
        => new InvalidOperationException(message, innerException);

    /// <summary>Creates a <see cref="NotSupportedException"/> without throwing it.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    /// <returns>The new exception.</returns>
    [DebuggerHidden]
    public static NotSupportedException NotSupported(string? message, Exception? innerException = null)
        => new NotSupportedException(message, innerException);

    /// <summary>Creates an <see cref="ArgumentException"/> from a formatted message without throwing it.</summary>
    /// <param name="message">The message format.</param>
    /// <param name="paramName">The name of the parameter, or null.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    /// <param name="args">Values for the message format. The message is used as-is when empty.</param>
    /// <returns>The new exception.</returns>
    [DebuggerHidden]
    public static ArgumentException Argument(string message, string? paramName = null, Exception? innerException = null, params object[] args)
        => new ArgumentException(FormatMessage(message, args), paramName, innerException);

    /// <summary>Creates an <see cref="ArgumentOutOfRangeException"/> from a formatted message without throwing it.</summary>
    /// <param name="message">The message format.</param>
    /// <param name="paramName">The name of the parameter, or null.</param>
    /// <param name="args">Values for the message format. The message is used as-is when empty.</param>
    /// <returns>The new exception.</returns>
    [DebuggerHidden]
    public static ArgumentOutOfRangeException ArgumentOutOfRange(string message, string? paramName, params object[] args)
    {
        return new ArgumentOutOfRangeException(paramName, FormatMessage(message, args));
    }

    /// <summary>Creates an <see cref="InvalidCastException"/> without throwing it.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="innerException">The inner exception, or null.</param>
    /// <returns>The new exception.</returns>
    [DebuggerHidden]
    public static InvalidCastException InvalidCast(string message, Exception? innerException = null)
        => new InvalidCastException(message, innerException);

    /// <summary>Creates an <see cref="InvalidCastException"/> with an error code without throwing it.</summary>
    /// <param name="message">The exception message.</param>
    /// <param name="errorCode">The HRESULT error code.</param>
    /// <returns>The new exception.</returns>
    [DebuggerHidden]
    public static InvalidCastException InvalidCast(string message, int errorCode)
        => new InvalidCastException(message, errorCode);

    // --- Internal helpers ---

    // CompareTo orders NaN below real numbers, which would allow a NaN lower bound.
    private static bool IsUnordered<T>(T value) => value switch
    {
        double d => double.IsNaN(d),
        float f => float.IsNaN(f),
#if NET5_0_OR_GREATER
        Half h => Half.IsNaN(h),
#endif
        _ => false
    };

    [DoesNotReturn]
    [DebuggerHidden]
    private static void ThrowRangeError(double value, string? paramName, string message)
        => throw new ArgumentOutOfRangeException(paramName, value, message);

    /// <summary>Creates <typeparamref name="TException"/> through the public constructor that matches <paramref name="args"/>.</summary>
    /// <typeparam name="TException">The exception type to create.</typeparam>
    /// <param name="args">The constructor arguments. Null is treated as empty.</param>
    /// <returns>The new exception.</returns>
    /// <exception cref="ArgumentException">Thrown when no public constructor matches <paramref name="args"/>.</exception>
    [DebuggerHidden]
    private static TException CreateAndGet<
#if NET5_0_OR_GREATER
        [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
#endif
        TException>(object?[] args)
        where TException : Exception
    {
        try
        {
            return (TException)Activator.CreateInstance(typeof(TException), args ?? Array.Empty<object>())!;
        }
        catch (MissingMethodException ex)
        {
            throw new ArgumentException(
                $"{typeof(TException).Name} has no public constructor matching the {(args?.Length ?? 0)} supplied argument(s).",
                ex);
        }
    }

    /// <summary>Formats the message only when arguments are given, so literal braces are safe otherwise.</summary>
    /// <param name="message">The message, possibly a format string.</param>
    /// <param name="args">Values for the format string, or null.</param>
    /// <returns>The formatted message.</returns>
    [DebuggerHidden]
    private static string FormatMessage(string message, object[]? args)
        => args != null && args.Length > 0 ? string.Format(message, args) : message;
    #endregion
}
