using System.Linq.Expressions;
using System.Reflection;

namespace SilverBullet.Extras;

/// <summary>
/// Provides a high-performance, thread-safe cache for compiled expression delegates (property getters/setters)
/// and PropertyInfo reflection metadata. Eliminates runtime compilation and reflection lookup overhead
/// by caching delegates and metadata objects across multiple invocations.
/// </summary>
/// <remarks>
/// One lock protects lookup, compilation, removal and count snapshots. A cache miss can block
/// other keys during compilation. Clearing entries does not invalidate previously returned delegates.
/// Callers are responsible for synchronizing access to the objects passed to those delegates.
/// </remarks>
/// <example>
/// <code>
/// // Strongly-typed property getter
/// var getter = ReflectionCache.GetOrCreateGetter&lt;Person, string&gt;("Name");
/// string name = getter(person);
///
/// // Boxed property setter
/// var setter = ReflectionCache.GetOrCreateSetterBoxed&lt;Person&gt;("Age");
/// setter(person, 30);
///
/// // PropertyInfo lookup
/// var propInfo = ReflectionCache.GetPropertyInfo&lt;Person&gt;("Name");
/// </code>
/// </example>
public static class ReflectionCache
{
    #region Fields
    /// <summary>Thread-safe cache for compiled expression delegates (getters and setters).</summary>
    private static readonly Dictionary<DelegateKey, object> _delegateCache = new();

    /// <summary>Thread-safe cache for PropertyInfo reflection metadata objects.</summary>
    private static readonly Dictionary<PropertyKey, PropertyInfo> _propertyCache = new();

    /// <summary>Synchronization primitive for thread-safe cache operations.</summary>
    private static readonly object _syncLock = new();
    #endregion

    #region Properties
    // --- Cache Inspection Properties ---
    /// <summary>
    /// Gets the current number of compiled delegates stored in the cache.
    /// </summary>
    /// <value>A non-negative integer representing the total cached delegate count.</value>
    /// <remarks>Thread-safe. Acquires a lock during read operation.</remarks>
    public static int DelegateCacheSize
    {
        get
        {
            lock (_syncLock)
            {
                return _delegateCache.Count;
            }
        }
    }

    /// <summary>
    /// Gets the current number of PropertyInfo objects stored in the cache.
    /// </summary>
    /// <value>A non-negative integer representing the total cached PropertyInfo count.</value>
    /// <remarks>Thread-safe. Acquires a lock during read operation.</remarks>
    public static int PropertyCacheSize
    {
        get
        {
            lock (_syncLock)
            {
                return _propertyCache.Count;
            }
        }
    }

    /// <summary>
    /// Gets the total number of cache entries across both delegate and property caches.
    /// </summary>
    /// <value>The sum of <see cref="DelegateCacheSize"/> and <see cref="PropertyCacheSize"/>.</value>
    public static int TotalCacheSize
    {
        get
        {
            lock (_syncLock)
            {
                return _delegateCache.Count + _propertyCache.Count;
            }
        }
    }
    #endregion

    #region Methods
    // --- Public API - Strongly-Typed Getters ---
    /// <summary>
    /// Gets or compiles a strongly-typed property getter delegate with thread-safe caching.
    /// </summary>
    /// <typeparam name="TSource">The source type containing the property.</typeparam>
    /// <typeparam name="TProperty">The property value type.</typeparam>
    /// <param name="propertyName">The case-sensitive property name.</param>
    /// <returns>A compiled delegate that retrieves the property value from an instance of <typeparamref name="TSource"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyName"/> is null or empty.</exception>
    /// <exception cref="ArgumentException">Thrown when the property is not found or is write-only.</exception>
    /// <remarks>
    /// <para>The first lookup compiles the getter. Later calls reuse it until the entry is cleared.</para>
    /// <para>Supports type conversion if <typeparamref name="TProperty"/> differs from the actual property type.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var nameGetter = ReflectionCache.GetOrCreateGetter&lt;Person, string&gt;("Name");
    /// string name = nameGetter(person);
    /// </code>
    /// </example>
    public static Func<TSource, TProperty> GetOrCreateGetter<TSource, TProperty>(string propertyName)
    {
        ThrowHelper.ThrowIfNullOrEmpty(propertyName);

        var key = new DelegateKey(typeof(TSource), propertyName, typeof(TProperty), isGetter: true);

        lock (_syncLock)
        {
            if (_delegateCache.TryGetValue(key, out var cached))
            {
                return (Func<TSource, TProperty>)cached;
            }

            var getter = CompileGetter<TSource, TProperty>(propertyName);
            _delegateCache[key] = getter;
            return getter;
        }
    }

    /// <summary>
    /// Gets or compiles a boxed property getter delegate that returns <see cref="object"/>.
    /// </summary>
    /// <typeparam name="TSource">The source type containing the property.</typeparam>
    /// <param name="propertyName">The case-sensitive property name.</param>
    /// <returns>A compiled delegate that retrieves the property value as a boxed object.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyName"/> is null or empty.</exception>
    /// <exception cref="ArgumentException">Thrown when the property is not found or is write-only.</exception>
    /// <remarks>
    /// Use this overload when the property type is unknown at compile time or when working with heterogeneous collections.
    /// </remarks>
    /// <example>
    /// <code>
    /// var getter = ReflectionCache.GetOrCreateGetterBoxed&lt;Person&gt;("Age");
    /// object age = getter(person); // Returns boxed int
    /// </code>
    /// </example>
    public static Func<TSource, object?> GetOrCreateGetterBoxed<TSource>(string propertyName)
    {
        ThrowHelper.ThrowIfNullOrEmpty(propertyName);

        var key = new DelegateKey(typeof(TSource), propertyName, typeof(object), isGetter: true);

        lock (_syncLock)
        {
            if (_delegateCache.TryGetValue(key, out var cached))
            {
                return (Func<TSource, object?>)cached;
            }

            var getter = CompileGetterBoxed<TSource>(propertyName);
            _delegateCache[key] = getter;
            return getter;
        }
    }

    // --- Public API - Strongly-Typed Setters ---
    /// <summary>
    /// Gets or compiles a strongly-typed property setter delegate with thread-safe caching.
    /// </summary>
    /// <typeparam name="TSource">The source type containing the property.</typeparam>
    /// <typeparam name="TProperty">The property value type.</typeparam>
    /// <param name="propertyName">The case-sensitive property name.</param>
    /// <returns>
    /// A compiled delegate that sets the property value on an instance of <typeparamref name="TSource"/>,
    /// or <see langword="null"/> if the property is read-only.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyName"/> is null or empty.</exception>
    /// <exception cref="ArgumentException">Thrown when the property is not found.</exception>
    /// <remarks>
    /// Returns <see langword="null"/> for read-only properties without throwing an exception.
    /// Supports type conversion if <typeparamref name="TProperty"/> differs from the actual property type.
    /// </remarks>
    /// <example>
    /// <code>
    /// var ageSetter = ReflectionCache.GetOrCreateSetter&lt;Person, int&gt;("Age");
    /// if (ageSetter != null)
    /// {
    ///     ageSetter(person, 30);
    /// }
    /// </code>
    /// </example>
    public static Action<TSource, TProperty>? GetOrCreateSetter<TSource, TProperty>(string propertyName)
    {
        ThrowHelper.ThrowIfNullOrEmpty(propertyName);

        var key = new DelegateKey(typeof(TSource), propertyName, typeof(TProperty), isGetter: false);

        lock (_syncLock)
        {
            if (_delegateCache.TryGetValue(key, out var cached))
            {
                return (Action<TSource, TProperty>?)cached;
            }

            var setter = CompileSetter<TSource, TProperty>(propertyName);
            if (setter is not null)
            {
                _delegateCache[key] = setter;
            }

            return setter;
        }
    }

    /// <summary>
    /// Gets or compiles a boxed property setter delegate that accepts <see cref="object"/>.
    /// </summary>
    /// <typeparam name="TSource">The source type containing the property.</typeparam>
    /// <param name="propertyName">The case-sensitive property name.</param>
    /// <returns>
    /// A compiled delegate that sets the property value from a boxed object,
    /// or <see langword="null"/> if the property is read-only.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyName"/> is null or empty.</exception>
    /// <exception cref="ArgumentException">Thrown when the property is not found.</exception>
    /// <remarks>
    /// Use this overload when the property type is unknown at compile time.
    /// Runtime type validation occurs during invocation.
    /// </remarks>
    /// <example>
    /// <code>
    /// var setter = ReflectionCache.GetOrCreateSetterBoxed&lt;Person&gt;("Age");
    /// if (setter != null)
    /// {
    ///     setter(person, 30); // Automatically unboxes int
    /// }
    /// </code>
    /// </example>
    public static Action<TSource, object?>? GetOrCreateSetterBoxed<TSource>(string propertyName)
    {
        ThrowHelper.ThrowIfNullOrEmpty(propertyName);

        var key = new DelegateKey(typeof(TSource), propertyName, typeof(object), isGetter: false);

        lock (_syncLock)
        {
            if (_delegateCache.TryGetValue(key, out var cached))
            {
                return (Action<TSource, object?>?)cached;
            }

            var setter = CompileSetterBoxed<TSource>(propertyName);
            if (setter is not null)
            {
                _delegateCache[key] = setter;
            }

            return setter;
        }
    }

    // --- Public API - PropertyInfo Lookup ---
    /// <summary>
    /// Gets or caches a <see cref="PropertyInfo"/> for the specified type and property name.
    /// </summary>
    /// <typeparam name="TSource">The source type containing the property.</typeparam>
    /// <param name="propertyName">The case-sensitive property name.</param>
    /// <returns>The cached or newly retrieved <see cref="PropertyInfo"/> object.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyName"/> is null or empty.</exception>
    /// <exception cref="ArgumentException">Thrown when the property is not found on <typeparamref name="TSource"/>.</exception>
    /// <remarks>
    /// <para>Successful reflection lookups are cached until cleared.</para>
    /// <para>Use this method when you need <see cref="PropertyInfo"/> for attribute inspection, metadata queries, or custom logic.</para>
    /// </remarks>
    /// <example>
    /// <code>
    /// var propInfo = ReflectionCache.GetPropertyInfo&lt;Person&gt;("Name");
    /// var attributes = propInfo.GetCustomAttributes(typeof(RequiredAttribute), true);
    /// </code>
    /// </example>
    public static PropertyInfo GetPropertyInfo<TSource>(string propertyName)
    {
        ThrowHelper.ThrowIfNullOrEmpty(propertyName);
        return GetOrCreatePropertyInfo(typeof(TSource), propertyName);
    }

    /// <summary>
    /// Gets or caches a <see cref="PropertyInfo"/> for the specified type and property name.
    /// </summary>
    /// <param name="sourceType">The source type containing the property.</param>
    /// <param name="propertyName">The case-sensitive property name.</param>
    /// <returns>The cached or newly retrieved <see cref="PropertyInfo"/> object.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="sourceType"/> or <paramref name="propertyName"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when the property is not found on <paramref name="sourceType"/>.</exception>
    /// <remarks>
    /// Non-generic overload for runtime type scenarios. Performance characteristics identical to generic version.
    /// </remarks>
    /// <example>
    /// <code>
    /// Type type = typeof(Person);
    /// var propInfo = ReflectionCache.GetPropertyInfo(type, "Name");
    /// </code>
    /// </example>
    public static PropertyInfo GetPropertyInfo(Type sourceType, string propertyName)
    {
        ThrowHelper.ThrowIfNull(sourceType, nameof(sourceType));
        ThrowHelper.ThrowIfNullOrEmpty(propertyName);
        return GetOrCreatePropertyInfo(sourceType, propertyName);
    }

    // --- Public API - Batch Operations ---
    /// <summary>
    /// Pre-warms the cache by compiling getters for multiple properties on a type.
    /// </summary>
    /// <typeparam name="TSource">The source type containing the properties.</typeparam>
    /// <param name="propertyNames">Collection of property names to pre-compile.</param>
    /// <returns>The number of successfully compiled getters.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyNames"/> is null.</exception>
    /// <remarks>
    /// Use this method during application initialization to avoid compilation overhead on first access.
    /// Invalid property names are silently skipped.
    /// </remarks>
    /// <example>
    /// <code>
    /// // Warm up cache during startup
    /// int count = ReflectionCache.PrewarmGetters&lt;Person&gt;(new[] { "Name", "Age", "Email" });
    /// Console.WriteLine($"Pre-compiled {count} getters");
    /// </code>
    /// </example>
    public static int PrewarmGetters<TSource>(IEnumerable<string> propertyNames)
    {
        ThrowHelper.ThrowIfNull(propertyNames, nameof(propertyNames));

        var count = 0;
        foreach (var propName in propertyNames)
        {
            try
            {
                GetOrCreateGetterBoxed<TSource>(propName);
                count++;
            }
            catch
            {
                // Skip invalid properties
            }
        }

        return count;
    }

    /// <summary>
    /// Pre-warms the cache by compiling setters for multiple properties on a type.
    /// </summary>
    /// <typeparam name="TSource">The source type containing the properties.</typeparam>
    /// <param name="propertyNames">Collection of property names to pre-compile.</param>
    /// <returns>The number of successfully compiled setters (excludes read-only properties).</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyNames"/> is null.</exception>
    /// <remarks>
    /// Read-only properties are skipped without counting. Invalid property names are silently skipped.
    /// </remarks>
    /// <example>
    /// <code>
    /// int count = ReflectionCache.PrewarmSetters&lt;Person&gt;(new[] { "Name", "Age", "Email" });
    /// Console.WriteLine($"Pre-compiled {count} setters");
    /// </code>
    /// </example>
    public static int PrewarmSetters<TSource>(IEnumerable<string> propertyNames)
    {
        ThrowHelper.ThrowIfNull(propertyNames, nameof(propertyNames));

        var count = 0;
        foreach (var propName in propertyNames)
        {
            try
            {
                var setter = GetOrCreateSetterBoxed<TSource>(propName);
                if (setter is not null)
                {
                    count++;
                }
            }
            catch
            {
                // Skip invalid properties
            }
        }

        return count;
    }

    /// <summary>
    /// Pre-warms the PropertyInfo cache for multiple properties on a type.
    /// </summary>
    /// <typeparam name="TSource">The source type containing the properties.</typeparam>
    /// <param name="propertyNames">Collection of property names to cache.</param>
    /// <returns>The number of successfully cached PropertyInfo objects.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="propertyNames"/> is null.</exception>
    /// <remarks>
    /// Use this during initialization for validation/introspection-heavy scenarios.
    /// </remarks>
    /// <example>
    /// <code>
    /// int count = ReflectionCache.PrewarmPropertyInfo&lt;Person&gt;(new[] { "Name", "Age", "Email" });
    /// </code>
    /// </example>
    public static int PrewarmPropertyInfo<TSource>(IEnumerable<string> propertyNames)
    {
        ThrowHelper.ThrowIfNull(propertyNames, nameof(propertyNames));

        var count = 0;
        foreach (var propName in propertyNames)
        {
            try
            {
                GetPropertyInfo<TSource>(propName);
                count++;
            }
            catch
            {
                // Skip invalid properties
            }
        }

        return count;
    }

    // --- Public API - Cache Management ---
    /// <summary>
    /// Removes all cached delegates and PropertyInfo objects from memory.
    /// </summary>
    /// <remarks>
    /// Thread-safe. Use this method to free memory or reset cache state during testing.
    /// Subsequent property accesses will trigger recompilation/reflection.
    /// </remarks>
    /// <example>
    /// <code>
    /// ReflectionCache.Clear(); // Reset cache state
    /// </code>
    /// </example>
    public static void Clear()
    {
        lock (_syncLock)
        {
            _delegateCache.Clear();
            _propertyCache.Clear();
        }
    }

    /// <summary>
    /// Removes all cached entries for a specific source type.
    /// </summary>
    /// <typeparam name="TSource">The source type whose cache entries should be removed.</typeparam>
    /// <returns>The number of entries removed.</returns>
    /// <remarks>
    /// Useful when a type's structure changes at runtime (rare scenarios like dynamic assembly reloading).
    /// </remarks>
    public static int ClearType<TSource>() => ClearType(typeof(TSource));

    /// <summary>
    /// Removes all cached entries for a specific source type.
    /// </summary>
    /// <param name="sourceType">The source type whose cache entries should be removed.</param>
    /// <returns>The number of entries removed.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="sourceType"/> is null.</exception>
    public static int ClearType(Type sourceType)
    {
        ThrowHelper.ThrowIfNull(sourceType, nameof(sourceType));

        lock (_syncLock)
        {
            var count = 0;

            var delegateKeysToRemove = new List<DelegateKey>();
            foreach (var key in _delegateCache.Keys)
            {
                if (key.SourceType == sourceType)
                {
                    delegateKeysToRemove.Add(key);
                }
            }

            foreach (var key in delegateKeysToRemove)
            {
                _delegateCache.Remove(key);
                count++;
            }

            var propertyKeysToRemove = new List<PropertyKey>();
            foreach (var key in _propertyCache.Keys)
            {
                if (key.SourceType == sourceType)
                {
                    propertyKeysToRemove.Add(key);
                }
            }

            foreach (var key in propertyKeysToRemove)
            {
                _propertyCache.Remove(key);
                count++;
            }

            return count;
        }
    }

    /// <summary>
    /// Generates a formatted diagnostic summary of current cache state.
    /// </summary>
    /// <returns>A multi-line string containing cache statistics and breakdown by operation type.</returns>
    /// <remarks>
    /// Output format:
    /// <code>
    /// ReflectionCache Statistics:
    ///   Delegates: 42 entries (28 getters, 14 setters)
    ///   PropertyInfo: 15 entries
    ///   Total: 57 entries
    /// </code>
    /// </remarks>
    /// <example>
    /// <code>
    /// Console.WriteLine(ReflectionCache.GetStatistics());
    /// </code>
    /// </example>
    public static string GetStatistics()
    {
        lock (_syncLock)
        {
            var getterCount = 0;
            var setterCount = 0;

            foreach (var key in _delegateCache.Keys)
            {
                if (key.IsGetter)
                {
                    getterCount++;
                }
                else
                {
                    setterCount++;
                }
            }

            return $@"ReflectionCache Statistics:
  Delegates: {_delegateCache.Count} entries ({getterCount} getters, {setterCount} setters)
  PropertyInfo: {_propertyCache.Count} entries
  Total: {_delegateCache.Count + _propertyCache.Count} entries";
        }
    }

    /// <summary>
    /// Gets detailed breakdown of cache entries by type.
    /// </summary>
    /// <returns>Dictionary mapping source type names to their entry counts.</returns>
    /// <remarks>
    /// Useful for identifying which types consume the most cache memory.
    /// </remarks>
    /// <example>
    /// <code>
    /// var breakdown = ReflectionCache.GetCacheBreakdown();
    /// foreach (var kvp in breakdown.OrderByDescending(x => x.Value))
    /// {
    ///     Console.WriteLine($"{kvp.Key}: {kvp.Value} entries");
    /// }
    /// </code>
    /// </example>
    public static Dictionary<string, int> GetCacheBreakdown()
    {
        lock (_syncLock)
        {
            var breakdown = new Dictionary<string, int>();

            foreach (var key in _delegateCache.Keys)
            {
                var typeName = key.SourceType.Name;
                breakdown[typeName] = breakdown.TryGetValue(typeName, out var count) ? count + 1 : 1;
            }

            foreach (var key in _propertyCache.Keys)
            {
                var typeName = key.SourceType.Name;
                breakdown[typeName] = breakdown.TryGetValue(typeName, out var count) ? count + 1 : 1;
            }

            return breakdown;
        }
    }

    // --- Private - Expression Compilation ---
    private static Func<TSource, TProperty> CompileGetter<TSource, TProperty>(string propertyName)
    {
        var propInfo = GetReadableProperty(typeof(TSource), propertyName);
        var parameter = Expression.Parameter(typeof(TSource), "source");
        var property = Expression.Property(parameter, propInfo);

        Expression body = property;
        if (property.Type != typeof(TProperty))
        {
            body = Expression.Convert(property, typeof(TProperty));
        }

        var lambda = Expression.Lambda<Func<TSource, TProperty>>(body, parameter);
        return lambda.Compile();
    }

    private static Func<TSource, object?> CompileGetterBoxed<TSource>(string propertyName)
    {
        var propInfo = GetReadableProperty(typeof(TSource), propertyName);
        var parameter = Expression.Parameter(typeof(TSource), "source");
        var property = Expression.Property(parameter, propInfo);
        var convert = Expression.Convert(property, typeof(object));
        var lambda = Expression.Lambda<Func<TSource, object?>>(convert, parameter);
        return lambda.Compile();
    }

    private static Action<TSource, TProperty>? CompileSetter<TSource, TProperty>(string propertyName)
    {
        var propInfo = GetOrCreatePropertyInfo(typeof(TSource), propertyName);

        if (!propInfo.CanWrite)
        {
            return null;
        }

        var sourceParam = Expression.Parameter(typeof(TSource), "source");
        var valueParam = Expression.Parameter(typeof(TProperty), "value");
        var property = Expression.Property(sourceParam, propInfo);

        Expression value = valueParam;
        if (valueParam.Type != property.Type)
        {
            value = Expression.Convert(valueParam, property.Type);
        }

        var assign = Expression.Assign(property, value);
        var lambda = Expression.Lambda<Action<TSource, TProperty>>(assign, sourceParam, valueParam);
        return lambda.Compile();
    }

    private static Action<TSource, object?>? CompileSetterBoxed<TSource>(string propertyName)
    {
        var propInfo = GetOrCreatePropertyInfo(typeof(TSource), propertyName);

        if (!propInfo.CanWrite)
        {
            return null;
        }

        var sourceParam = Expression.Parameter(typeof(TSource), "source");
        var valueParam = Expression.Parameter(typeof(object), "value");
        var property = Expression.Property(sourceParam, propInfo);
        var convert = Expression.Convert(valueParam, property.Type);
        var assign = Expression.Assign(property, convert);
        var lambda = Expression.Lambda<Action<TSource, object?>>(assign, sourceParam, valueParam);
        return lambda.Compile();
    }

    // --- Private - PropertyInfo Lookup & Resolution ---
    private static PropertyInfo GetReadableProperty(Type sourceType, string propertyName)
    {
        var propInfo = GetOrCreatePropertyInfo(sourceType, propertyName);
        ThrowHelper.ThrowIfInvalidArgument(!propInfo.CanRead, $"Property '{propertyName}' on type '{sourceType.Name}' is write-only.");

        return propInfo;
    }

    private static PropertyInfo GetOrCreatePropertyInfo(Type sourceType, string propertyName)
    {
        var key = new PropertyKey(sourceType, propertyName);

        lock (_syncLock)
        {
            if (_propertyCache.TryGetValue(key, out var cached))
            {
                return cached;
            }

            var propInfo = sourceType.GetProperty(propertyName);
            ThrowHelper.ThrowIfInvalidArgument(propInfo is null, $"Property '{propertyName}' not found on type '{sourceType.Name}'.");

            _propertyCache[key] = propInfo!;
            return propInfo!;
        }
    }
    #endregion

    #region Nested Types
    /// <summary>
    /// Immutable cache key for PropertyInfo lookups (SourceType + PropertyName).
    /// </summary>
    private readonly struct PropertyKey : IEquatable<PropertyKey>
    {
        #region Constructor
        /// <summary>Initializes a new instance of the <see cref="PropertyKey"/> struct.</summary>
        /// <param name="sourceType">The declaring type containing the target property.</param>
        /// <param name="propertyName">The case-sensitive name of the target property.</param>
        public PropertyKey(Type sourceType, string propertyName)
        {
            SourceType = sourceType;
            PropertyName = propertyName;
        }
        #endregion

        #region Fields
        /// <summary>The declaring type containing the target property.</summary>
        public readonly Type SourceType;

        /// <summary>The case-sensitive name of the target property.</summary>
        public readonly string PropertyName;
        #endregion

        #region Methods
        // --- Equality & Hashing ---
        /// <summary>Indicates whether the current property key is equal to another property key.</summary>
        /// <param name="other">A property key to compare with this instance.</param>
        /// <returns><see langword="true"/> if the current property key is equal to the <paramref name="other"/> parameter; otherwise, <see langword="false"/>.</returns>
        public bool Equals(PropertyKey other) =>
            SourceType == other.SourceType &&
            PropertyName == other.PropertyName;

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is PropertyKey other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                return (SourceType.GetHashCode() * 397) ^ PropertyName.GetHashCode();
            }
        }

        /// <inheritdoc />
        public override string ToString() => $"{SourceType.Name}.{PropertyName}";
        #endregion
    }

    /// <summary>
    /// Immutable cache key for compiled delegate lookups (SourceType + PropertyName + PropertyType + IsGetter).
    /// </summary>
    private readonly struct DelegateKey : IEquatable<DelegateKey>
    {
        #region Constructor
        /// <summary>Initializes a new instance of the <see cref="DelegateKey"/> struct.</summary>
        /// <param name="sourceType">The declaring type containing the target property.</param>
        /// <param name="propertyName">The case-sensitive name of the target property.</param>
        /// <param name="propertyType">The expected data type of the property value.</param>
        /// <param name="isGetter"><see langword="true"/> if key targets a getter delegate; otherwise, <see langword="false"/> for setter.</param>
        public DelegateKey(Type sourceType, string propertyName, Type propertyType, bool isGetter)
        {
            ThrowHelper.ThrowIfNull(sourceType, nameof(sourceType));
            ThrowHelper.ThrowIfNull(propertyName, nameof(propertyName));
            ThrowHelper.ThrowIfNull(propertyType, nameof(propertyType));

            SourceType = sourceType;
            PropertyName = propertyName;
            PropertyType = propertyType;
            IsGetter = isGetter;
        }
        #endregion

        #region Fields
        /// <summary>The declaring type containing the target property.</summary>
        public readonly Type SourceType;

        /// <summary>The case-sensitive name of the target property.</summary>
        public readonly string PropertyName;

        /// <summary>The expected data type of the property value.</summary>
        public readonly Type PropertyType;

        /// <summary>Indicates whether the key targets a getter delegate (<see langword="true"/>) or a setter (<see langword="false"/>).</summary>
        public readonly bool IsGetter;
        #endregion

        #region Methods
        // --- Equality & Hashing ---
        /// <summary>Indicates whether the current delegate key is equal to another delegate key.</summary>
        /// <param name="other">A delegate key to compare with this instance.</param>
        /// <returns><see langword="true"/> if the current delegate key is equal to the <paramref name="other"/> parameter; otherwise, <see langword="false"/>.</returns>
        public bool Equals(DelegateKey other) =>
            SourceType == other.SourceType &&
            PropertyName == other.PropertyName &&
            PropertyType == other.PropertyType &&
            IsGetter == other.IsGetter;

        /// <inheritdoc />
        public override bool Equals(object? obj) => obj is DelegateKey other && Equals(other);

        /// <inheritdoc />
        public override int GetHashCode()
        {
            unchecked
            {
                var hash = SourceType.GetHashCode();
                hash = (hash * 397) ^ PropertyName.GetHashCode();
                hash = (hash * 397) ^ PropertyType.GetHashCode();
                hash = (hash * 397) ^ IsGetter.GetHashCode();
                return hash;
            }
        }

        /// <inheritdoc />
        public override string ToString() =>
            $"{SourceType.Name}.{PropertyName}: {PropertyType.Name} ({(IsGetter ? "Getter" : "Setter")})";
        #endregion
    }
    #endregion
}
