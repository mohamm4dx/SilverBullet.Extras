using System.Text;

namespace SilverBullet.Extras;

/// <summary>
/// Provides a high-performance, thread-safe pool for <see cref="StringBuilder"/> instances
/// utilizing a <see cref="ThreadStaticAttribute"/> fast-path to eliminate lock contention
/// and minimize garbage collection allocations.
/// </summary>
public static class StringBuilderPool
{
    #region Constants
    /// <summary>
    /// The default initial capacity assigned to rented <see cref="StringBuilder"/> instances.
    /// </summary>
    public const int DefaultCapacity = 256;

    /// <summary>
    /// The maximum capacity of a <see cref="StringBuilder"/> instance allowed to be retained in the pool.
    /// Instances exceeding this threshold are discarded to prevent excessive memory retention.
    /// </summary>
    public const int MaxPooledCapacity = 4096;
    #endregion

    #region Fields
    [ThreadStatic]
    private static StringBuilder? t_cachedInstance;
    #endregion

    #region Methods
    // --- Core Pool Operations ---

    /// <summary>
    /// Rents a <see cref="StringBuilder"/> instance from the thread-local pool or allocates a new one if unavailable.
    /// </summary>
    /// <param name="capacity">The minimum capacity required for the rented builder.</param>
    /// <returns>A clean, empty <see cref="StringBuilder"/> instance ready for use.</returns>
    public static StringBuilder Rent(int capacity = DefaultCapacity)
    {
        ThrowHelper.ThrowIfOutOfRange(capacity < 0, "Capacity cannot be negative.", nameof(capacity));

        StringBuilder? sb = t_cachedInstance;
        if (sb is not null)
        {
            t_cachedInstance = null;
            sb.Clear();

            if (sb.Capacity < capacity)
            {
                sb.Capacity = capacity;
            }

            return sb;
        }

        return new StringBuilder(Math.Max(capacity, DefaultCapacity));
    }

    /// <summary>
    /// Returns a rented <see cref="StringBuilder"/> instance to the pool.
    /// Instances with a capacity greater than <see cref="MaxPooledCapacity"/> are ignored to release large memory blocks.
    /// </summary>
    /// <param name="sb">The <see cref="StringBuilder"/> instance to return. Safe to pass <see langword="null"/>.</param>
    public static void Return(StringBuilder? sb)
    {
        if (sb is null)
        {
            return;
        }

        if (sb.Capacity <= MaxPooledCapacity)
        {
            sb.Clear();
            t_cachedInstance = sb;
        }
    }

    /// <summary>
    /// Extracts the accumulated string from the <see cref="StringBuilder"/> and immediately returns the instance to the pool.
    /// </summary>
    /// <param name="sb">The builder instance to extract from and return.</param>
    /// <returns>The resulting string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="sb"/> is null.</exception>
    public static string GetStringAndReturn(StringBuilder sb)
    {
        ThrowHelper.ThrowIfNull(sb, nameof(sb));

        string result = sb.ToString();
        Return(sb);
        return result;
    }

    /// <summary>
    /// Extracts a substring from the <see cref="StringBuilder"/> and immediately returns the instance to the pool.
    /// </summary>
    /// <param name="sb">The builder instance to extract from and return.</param>
    /// <param name="startIndex">The starting character position of the substring.</param>
    /// <param name="length">The number of characters in the substring.</param>
    /// <returns>The resulting substring.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="sb"/> is null.</exception>
    public static string GetStringAndReturn(StringBuilder sb, int startIndex, int length)
    {
        ThrowHelper.ThrowIfNull(sb, nameof(sb));

        string result = sb.ToString(startIndex, length);
        Return(sb);
        return result;
    }

    // --- Scope / RAII Helpers ---

    /// <summary>
    /// Rents a <see cref="StringBuilder"/> encapsulated within a disposable <see cref="BuilderScope"/>
    /// to ensure deterministic recycling upon scope disposal.
    /// </summary>
    /// <param name="capacity">The minimum capacity required.</param>
    /// <returns>A <see cref="BuilderScope"/> managing the rented builder's lifetime.</returns>
    public static BuilderScope RentScope(int capacity = DefaultCapacity)
    {
        return new BuilderScope(Rent(capacity));
    }

    /// <summary>
    /// Rents a <see cref="StringBuilder"/> encapsulated within a disposable <see cref="BuilderScope"/>,
    /// exposing the instance directly via an out parameter.
    /// </summary>
    /// <param name="builder">Outputs the rented <see cref="StringBuilder"/> instance.</param>
    /// <param name="capacity">The minimum capacity required.</param>
    /// <returns>A <see cref="BuilderScope"/> managing the rented builder's lifetime.</returns>
    public static BuilderScope RentScope(out StringBuilder builder, int capacity = DefaultCapacity)
    {
        builder = Rent(capacity);
        return new BuilderScope(builder);
    }

    // --- Functional Builders ---

    /// <summary>
    /// Executes a build action using a rented <see cref="StringBuilder"/> and returns the formatted string,
    /// guaranteeing the builder is safely recycled even if an exception occurs.
    /// </summary>
    /// <param name="action">The delegate configuring the builder content.</param>
    /// <param name="capacity">The minimum initial capacity.</param>
    /// <returns>The generated string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="action"/> is null.</exception>
    public static string BuildString(Action<StringBuilder> action, int capacity = DefaultCapacity)
    {
        ThrowHelper.ThrowIfNull(action, nameof(action));

        StringBuilder sb = Rent(capacity);
        try
        {
            action(sb);
            return sb.ToString();
        }
        finally
        {
            Return(sb);
        }
    }

    /// <summary>
    /// Executes a zero-allocation build action with custom state using a rented <see cref="StringBuilder"/>,
    /// returning the formatted string and recycling the instance.
    /// </summary>
    /// <typeparam name="TState">The type of the state object passed to avoid delegate closure allocations.</typeparam>
    /// <param name="state">The state object consumed by the build delegate.</param>
    /// <param name="action">The delegate configuring the builder content using the state.</param>
    /// <param name="capacity">The minimum initial capacity.</param>
    /// <returns>The generated string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="action"/> is null.</exception>
    public static string BuildString<TState>(TState state, Action<StringBuilder, TState> action, int capacity = DefaultCapacity)
    {
        ThrowHelper.ThrowIfNull(action, nameof(action));

        StringBuilder sb = Rent(capacity);
        try
        {
            action(sb, state);
            return sb.ToString();
        }
        finally
        {
            Return(sb);
        }
    }
    #endregion

    #region Nested Types
    /// <summary>
    /// A stack-only <see langword="ref struct"/> that facilitates deterministic recycling of rented
    /// <see cref="StringBuilder"/> instances via the C# <c>using</c> statement.
    /// </summary>
    public ref struct BuilderScope
    {
        #region Constructor
        /// <summary>
        /// Initializes a new instance of the <see cref="BuilderScope"/> struct wrapping a rented builder.
        /// </summary>
        /// <param name="builder">The rented builder instance.</param>
        internal BuilderScope(StringBuilder builder)
        {
            _builder = builder;
        }
        #endregion

        #region Fields
        private StringBuilder? _builder;
        #endregion

        #region Properties
        /// <summary>
        /// Gets the underlying rented <see cref="StringBuilder"/> instance.
        /// </summary>
        /// <exception cref="ObjectDisposedException">Thrown when accessed after disposal.</exception>
        public readonly StringBuilder Builder
        {
            get
            {
                ThrowHelper.ThrowIfDisposed(_builder is null);

                return _builder;
            }
        }
        #endregion

        #region Methods
        // --- Append Operations ---

        /// <summary>
        /// Appends text to the underlying builder.
        /// </summary>
        /// <param name="value">The string to append.</param>
        /// <returns>The current scope instance for chaining.</returns>
        public readonly BuilderScope Append(string? value)
        {
            Builder.Append(value);
            return this;
        }

        /// <summary>
        /// Appends a line of text to the underlying builder.
        /// </summary>
        /// <param name="value">The string to append as a line.</param>
        /// <returns>The current scope instance for chaining.</returns>
        public readonly BuilderScope AppendLine(string? value = null)
        {
            if (value is null)
            {
                Builder.AppendLine();
            }
            else
            {
                Builder.AppendLine(value);
            }

            return this;
        }

        // --- Conversion & Disposal ---

        /// <summary>
        /// Converts the accumulated content of the underlying builder to a string without returning the builder.
        /// </summary>
        /// <returns>The current string content.</returns>
        public override readonly string ToString()
        {
            return _builder?.ToString() ?? string.Empty;
        }

        /// <summary>
        /// Converts the accumulated content to a string and immediately disposes and returns the builder to the pool.
        /// </summary>
        /// <returns>The resulting string content.</returns>
        public string ToStringAndDispose()
        {
            if (_builder is null)
            {
                return string.Empty;
            }

            string result = _builder.ToString();
            Dispose();
            return result;
        }

        /// <summary>
        /// Returns the wrapped <see cref="StringBuilder"/> instance back to the pool and invalidates the scope.
        /// </summary>
        public void Dispose()
        {
            if (_builder is not null)
            {
                Return(_builder);
                _builder = null;
            }
        }
        #endregion
    }
    #endregion
}
