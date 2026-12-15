using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Net.Sockets;
using System.Numerics;
using System.Reflection;

namespace SilverBullet.Extras;

/// <summary>
/// Provides comprehensive reflection helpers for type inspection, dynamic invocation, private member access, expression tree analysis, and metadata extraction.
/// Consolidates utilities from both ReflectionExtensions and ExpressionUtil for a unified reflection API.
/// </summary>
public static class ReflectionExtensions
{
    #region Constants
    private const BindingFlags AllInstance = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
    private const BindingFlags AllStatic = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static;
    #endregion

    #region Fields
    private static readonly HashSet<Type> NumericTypes = new HashSet<Type>
    {
        typeof(int), typeof(double), typeof(decimal),
        typeof(long), typeof(short), typeof(sbyte),
        typeof(byte), typeof(ulong), typeof(ushort),
        typeof(uint), typeof(float), typeof(BigInteger)
    };
    #endregion

    #region Methods
    // --- Expression Tree Utilities ---
    /// <summary>
    /// Extracts the property name from a property selector expression.
    /// </summary>
    /// <typeparam name="TBlock">The block type.</typeparam>
    /// <typeparam name="TProp">The property type.</typeparam>
    /// <param name="selector">The property selector expression (e.g., b => b.PropertyName).</param>
    /// <returns>The property name as a string.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="selector"/> is null.</exception>
    /// <exception cref="ArgumentException">The expression is not a simple property access.</exception>
    public static string GetPropertyName<TBlock, TProp>(this Expression<Func<TBlock, TProp>> selector)
    {
        ThrowHelper.ThrowIfNull(selector, nameof(selector));

        // Handle: b => b.PropertyName
        if (selector.Body is MemberExpression memberExpr)
        {
            return memberExpr.Member.Name;
        }

        // Handle: b => (TProp)b.PropertyName (unbox/cast)
        if (selector.Body is UnaryExpression { NodeType: ExpressionType.Convert } unaryExpr
            && unaryExpr.Operand is MemberExpression innerMember)
        {
            return innerMember.Member.Name;
        }

        throw new ArgumentException(
            $"Expression must be a simple property access (e.g., b => b.PropertyName). Got: {selector}",
            nameof(selector));
    }

    /// <summary>
    /// Determines whether an expression represents a property access.
    /// </summary>
    /// <param name="expression">The expression to analyze; may be null.</param>
    /// <returns>True if the expression is a property access; otherwise false.</returns>
    public static bool IsPropertyAccess([NotNullWhen(true)] this Expression? expression)
    {
        return expression is MemberExpression memberExpr &&
               memberExpr.Member is PropertyInfo;
    }

    /// <summary>
    /// Extracts the PropertyInfo from a member expression.
    /// </summary>
    /// <param name="expression">The expression to analyze; may be null.</param>
    /// <returns>The PropertyInfo if the expression is a property access; otherwise null.</returns>
    public static PropertyInfo? GetPropertyInfoFromExpression(this Expression? expression)
    {
        if (expression is MemberExpression memberExpr &&
            memberExpr.Member is PropertyInfo propInfo)
        {
            return propInfo;
        }

        return null;
    }

    /// <summary>
    /// Extracts the actual collection type from a property selector expression.
    /// This method retrieves the declared property type (e.g., List&lt;T&gt;, ObservableCollection&lt;T&gt;)
    /// from the expression tree, enabling type-accurate instantiation of collection properties.
    /// </summary>
    /// <typeparam name="TSource">The source object type containing the property.</typeparam>
    /// <typeparam name="TProperty">The property return type (typically IList&lt;T&gt; or derived).</typeparam>
    /// <param name="propertySelector">Expression selecting the collection property (e.g., x => x.Items).</param>
    /// <returns>
    /// The actual property type if the expression is a simple property access;
    /// otherwise the generic parameter type <typeparamref name="TProperty"/>.
    /// </returns>
    /// <remarks>
    /// This method is optimized for expression-based collection type detection:
    /// <list type="bullet">
    /// <item>Handles direct property access: x => x.Items</item>
    /// <item>Handles interface conversions: x => (IList&lt;T&gt;)x.Items</item>
    /// <item>Returns compile-time type as fallback</item>
    /// <item>No runtime reflection overhead on delegate internals</item>
    /// </list>
    /// </remarks>
    /// <example>
    /// <code>
    /// Expression&lt;Func&lt;MyBlock, IList&lt;Item&gt;?&gt;&gt; expr = b => b.Items;
    /// Type actualType = expr.ExtractCollectionType();
    /// // If Items is List&lt;Item&gt;, returns typeof(List&lt;Item&gt;)
    /// // If Items is ObservableCollection&lt;Item&gt;, returns typeof(ObservableCollection&lt;Item&gt;)
    /// </code>
    /// </example>
    public static Type ExtractCollectionType<TSource, TProperty>(
        this Expression<Func<TSource, TProperty?>> propertySelector)
    {
        ThrowHelper.ThrowIfNull(propertySelector, nameof(propertySelector));

        // Handle: x => x.Property
        if (propertySelector.Body is MemberExpression memberExpr &&
            memberExpr.Member is PropertyInfo propInfo)
        {
            return propInfo.PropertyType;
        }

        // Handle: x => (TProperty)x.Property (interface cast/conversion)
        if (propertySelector.Body is UnaryExpression { NodeType: ExpressionType.Convert } unaryExpr &&
            unaryExpr.Operand is MemberExpression innerMember &&
            innerMember.Member is PropertyInfo innerProp)
        {
            return innerProp.PropertyType;
        }

        // Fallback: return the declared generic type parameter
        return typeof(TProperty);
    }

    /// <summary>
    /// Extracts the actual property type from a compiled getter delegate.
    /// This method inspects the delegate's closure fields to find Expression trees
    /// and extract PropertyInfo, enabling runtime type detection from Func&lt;&gt; delegates.
    /// </summary>
    /// <typeparam name="TSource">The source object type containing the property.</typeparam>
    /// <typeparam name="TProperty">The property return type (typically IList&lt;T&gt; or derived).</typeparam>
    /// <param name="getter">Compiled getter function.</param>
    /// <returns>
    /// The actual property type if extraction succeeds; otherwise <typeparamref name="TProperty"/>.
    /// </returns>
    /// <remarks>
    /// This overload supports legacy delegate-based APIs. The Expression-based overload is preferred
    /// for new code as it provides compile-time type safety and better performance.
    /// </remarks>
    public static Type ExtractCollectionType<TSource, TProperty>(this Func<TSource, TProperty?> getter)
    {
        ThrowHelper.ThrowIfNull(getter, nameof(getter));

        try
        {
            // Try to get property info from the delegate's target closure
            if (getter.Target != null)
            {
                var targetType = getter.Target.GetType();
                var fields = targetType.GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

                foreach (var field in fields)
                {
                    if (field.FieldType.IsGenericType)
                    {
                        var genericDef = field.FieldType.GetGenericTypeDefinition();
                        if (genericDef == typeof(Expression<>))
                        {
                            // Extract from Expression<Func<TSource, TProperty?>>
                            var expr = field.GetValue(getter.Target) as LambdaExpression;
                            if (expr?.Body is MemberExpression memberExpr)
                            {
                                if (memberExpr.Member is PropertyInfo propInfo)
                                {
                                    return propInfo.PropertyType;
                                }
                            }
                        }
                    }
                }
            }

            // Fallback: return the declared return type
            return typeof(TProperty);
        }
        catch
        {
            return typeof(TProperty);
        }
    }

    /// <summary>
    /// Creates a cached, compiled property getter by name.
    /// </summary>
    /// <typeparam name="TBlock">The block type.</typeparam>
    /// <param name="propertyName">The property name.</param>
    /// <param name="parameterName">The name to use for the lambda parameter (unused, kept for compatibility).</param>
    /// <returns>A compiled getter function, or null if the property doesn't exist.</returns>
    public static Func<TBlock, object?>? CreatePropertyGetter<TBlock>(this string propertyName, string parameterName = "block")
    {
        var propInfo = typeof(TBlock).GetProperty(propertyName);
        if (propInfo == null) return null;

        // ⚡ Use cached compilation instead of Expression.Compile() every time
        return ReflectionCache.GetOrCreateGetterBoxed<TBlock>(propertyName);
    }

    /// <summary>
    /// Creates a property accessor expression (getter) for a strongly-typed property.
    /// </summary>
    /// <typeparam name="TBlock">The block type.</typeparam>
    /// <typeparam name="TProp">The property type.</typeparam>
    /// <param name="propertyName">The property name.</param>
    /// <param name="parameterName">The name to use for the lambda parameter (default: "b").</param>
    /// <returns>An expression tree representing the property getter.</returns>
    public static Expression<Func<TBlock, TProp>> GetPropertyAccessor<TBlock, TProp>(this string propertyName, string parameterName = "b")
    {
        var parameter = Expression.Parameter(typeof(TBlock), parameterName);
        var property = Expression.Property(parameter, propertyName);
        return Expression.Lambda<Func<TBlock, TProp>>(property, parameter);
    }

    /// <summary>
    /// Creates a cached, compiled property setter by name.
    /// </summary>
    /// <typeparam name="TBlock">The block type.</typeparam>
    /// <typeparam name="TProp">The property type.</typeparam>
    /// <param name="propertyName">The property name.</param>
    /// <param name="blockParamName">The name to use for the block parameter (unused, kept for compatibility).</param>
    /// <param name="valueParamName">The name to use for the value parameter (unused, kept for compatibility).</param>
    /// <returns>A compiled setter delegate, or null if the property doesn't exist.</returns>
    public static Action<TBlock, TProp>? CreatePropertySetter<TBlock, TProp>(this string propertyName, string blockParamName = "b", string valueParamName = "value")
    {
        var propInfo = typeof(TBlock).GetProperty(propertyName);
        if (propInfo == null || !propInfo.CanWrite) return null;

        // ⚡ Use cached compilation instead of Expression.Compile() every time
        return ReflectionCache.GetOrCreateSetter<TBlock, TProp>(propertyName);
    }

    // --- Property Validation & Access ---
    /// <summary>
    /// Validates that a property exists on the specified type.
    /// </summary>
    /// <typeparam name="TBlock">The block type.</typeparam>
    /// <param name="propertyName">The property name to validate.</param>
    /// <returns>True if the property exists; otherwise false.</returns>
    public static bool PropertyExists<TBlock>(string propertyName)
    {
        return typeof(TBlock).GetProperty(propertyName) != null;
    }

    /// <summary>
    /// Gets the value of a private or non-public instance property.
    /// </summary>
    /// <typeparam name="T">The expected type of the property value.</typeparam>
    /// <param name="obj">The target object instance.</param>
    /// <param name="propName">The name of the property.</param>
    /// <returns>The property value cast to <typeparamref name="T"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="obj"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the property is not found.</exception>
    [return: MaybeNull]
    public static T GetPrivatePropertyValue<T>(this object obj, string propName)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));
        Type type = obj.GetType();
        PropertyInfo? pi = type.GetPropertyDeep(propName, AllInstance);
        ThrowHelper.ThrowIfOutOfRange(pi == null, $"Property '{propName}' was not found in Type '{type.FullName}'.");
        return (T)pi!.GetValue(obj, null)!;
    }

    /// <summary>
    /// Sets the value of a private or non-public instance property.
    /// </summary>
    /// <typeparam name="T">The data type of the property value.</typeparam>
    /// <param name="obj">The target object instance.</param>
    /// <param name="propName">The name of the property.</param>
    /// <param name="val">The new property value.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="obj"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the property is not found.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the property has no setter.</exception>
    public static void SetPrivatePropertyValue<T>(this object obj, string propName, [AllowNull] T val)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));
        Type type = obj.GetType();
        PropertyInfo? pi = type.GetPropertyDeep(propName, AllInstance);
        ThrowHelper.ThrowIfOutOfRange(pi == null, $"Property '{propName}' was not found in Type '{type.FullName}'.");
        ThrowHelper.ThrowIfInvalidOperation(!pi!.CanWrite, $"Property '{propName}' has no setter.");

        pi.SetValue(obj, val, null);
    }

    /// <summary>
    /// Gets the value of a public instance property.
    /// </summary>
    /// <typeparam name="T">The expected type of the property value.</typeparam>
    /// <param name="obj">The target object instance.</param>
    /// <param name="propName">The name of the property.</param>
    /// <returns>The property value cast to <typeparamref name="T"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="obj"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the property is not found.</exception>
    [return: MaybeNull]
    public static T GetPublicProperty<T>(this object obj, string propName)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));
        Type type = obj.GetType();
        PropertyInfo? pi = type.GetPropertyDeep(propName, BindingFlags.Instance | BindingFlags.Public);
        ThrowHelper.ThrowIfOutOfRange(pi == null, $"Property '{propName}' was not found in Type '{type.FullName}'.");
        return (T)pi!.GetValue(obj)!;
    }

    /// <summary>
    /// Sets the value of a public instance property.
    /// </summary>
    /// <typeparam name="T">The data type of the property value.</typeparam>
    /// <param name="obj">The target object instance.</param>
    /// <param name="propName">The name of the property.</param>
    /// <param name="val">The new property value.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="obj"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the property is not found.</exception>
    public static void SetPublicProperty<T>(this object obj, string propName, [AllowNull] T val)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));
        Type type = obj.GetType();
        PropertyInfo? pi = type.GetPropertyDeep(propName, BindingFlags.Instance | BindingFlags.Public);
        ThrowHelper.ThrowIfOutOfRange(pi == null, $"Property '{propName}' was not found in Type '{type.FullName}'.");
        pi!.SetValue(obj, val);
    }

    /// <summary>
    /// Checks whether a public instance property exists on the object.
    /// </summary>
    /// <param name="obj">The target object.</param>
    /// <param name="propName">The name of the property.</param>
    /// <returns><see langword="true"/> if the property exists; otherwise, <see langword="false"/>.</returns>
    public static bool HasPublicProperty([NotNullWhen(true)] this object? obj, string propName)
    {
        if (obj is null)
        {
            return false;
        }

        return obj.GetType().GetPropertyDeep(propName, BindingFlags.Instance | BindingFlags.Public) != null;
    }

    /// <summary>
    /// Tries to read a property value without throwing if it is missing, unreadable, or cannot be converted.
    /// </summary>
    /// <typeparam name="T">The expected target type.</typeparam>
    /// <param name="obj">The source object to inspect.</param>
    /// <param name="propName">The name of the property (case-insensitive).</param>
    /// <param name="value">The value if found and convertible; otherwise the default value.</param>
    /// <returns><see langword="true"/> if a value was produced; otherwise, <see langword="false"/>.</returns>
    /// <remarks>Conversion uses <see cref="Convert.ChangeType(object, Type)"/> for <see cref="IConvertible"/> values only.</remarks>
    public static bool TryGetPropertyValue<T>([NotNullWhen(true)] this object? obj, [NotNullWhen(true)] string? propName, [MaybeNull] out T value)
    {
        value = default!;
        if (obj is null || string.IsNullOrWhiteSpace(propName))
        {
            return false;
        }

        PropertyInfo? prop = obj.GetType().GetPropertyDeep(propName, AllInstance | BindingFlags.IgnoreCase);
        if (prop == null || !prop.CanRead)
        {
            return false;
        }

        try
        {
            object? raw = prop.GetValue(obj);
            if (raw is T casted)
            {
                value = casted;
                return true;
            }

            if (raw is null)
            {
                return !typeof(T).IsValueType || Nullable.GetUnderlyingType(typeof(T)) != null;
            }

            if (raw is IConvertible)
            {
                Type targetType = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
                value = (T)Convert.ChangeType(raw, targetType);
                return true;
            }
        }
        catch (Exception ex) when (ex is TargetInvocationException || ex is InvalidCastException || ex is FormatException || ex is OverflowException || ex is ArgumentException)
        {
        }

        return false;
    }

    /// <summary>
    /// Finds a property by walking up the type hierarchy one level at a time.
    /// </summary>
    /// <param name="type">The starting type.</param>
    /// <param name="propName">The name of the property.</param>
    /// <param name="flags">The reflection search flags.</param>
    /// <returns>The first matching <see cref="PropertyInfo"/>, or <see langword="null"/>.</returns>
    /// <remarks>This avoids <see cref="AmbiguousMatchException"/> when a derived type hides a base property with <c>new</c>.</remarks>
    public static PropertyInfo? GetPropertyDeep(this Type? type, string propName, BindingFlags flags)
    {
        while (type != null && type != typeof(object))
        {
            PropertyInfo? prop = type.GetProperty(propName, flags | BindingFlags.DeclaredOnly);
            if (prop != null)
            {
                return prop;
            }

            type = type.BaseType;
        }

        return null;
    }

    // --- Field Access ---
    /// <summary>
    /// Gets the value of a field from the object's type hierarchy.
    /// </summary>
    /// <typeparam name="T">The data type of the field value.</typeparam>
    /// <param name="obj">The object to read from.</param>
    /// <param name="fieldName">The name of the field.</param>
    /// <param name="bindingFlags">Binding flags for the search.</param>
    /// <returns>The field value cast to <typeparamref name="T"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="obj"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the field is not found.</exception>
    [return: MaybeNull]
    public static T GetPrivateFieldValue<T>(this object obj, string fieldName, BindingFlags bindingFlags = default)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));
        Type type = obj.GetType();
        FieldInfo? fi = FindField(type, fieldName, bindingFlags == default ? AllInstance : bindingFlags);
        ThrowHelper.ThrowIfOutOfRange(fi == null, $"Field '{fieldName}' was not found in Type '{type.FullName}'.");
        return (T)fi!.GetValue(obj)!;
    }

    /// <summary>
    /// Gets a static field from the object's type hierarchy.
    /// </summary>
    /// <param name="obj">The object whose type is searched.</param>
    /// <param name="fieldName">The name of the static field.</param>
    /// <returns>The <see cref="FieldInfo"/> for the field.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="obj"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the static field is not found.</exception>
    public static FieldInfo GetPrivateStaticField(this object obj, string fieldName)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));
        Type type = obj.GetType();
        FieldInfo? fi = FindField(type, fieldName, AllStatic);
        ThrowHelper.ThrowIfOutOfRange(fi == null, $"Static field '{fieldName}' was not found in Type '{type.FullName}'.");
        return fi!;
    }

    /// <summary>
    /// Sets a field value in the object's type hierarchy.
    /// </summary>
    /// <typeparam name="T">The data type of the field value.</typeparam>
    /// <param name="obj">The target object.</param>
    /// <param name="fieldName">The name of the field.</param>
    /// <param name="val">The new field value.</param>
    /// <param name="bindingAttr">Binding flags for the search.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="obj"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown if the field is not found.</exception>
    public static void SetPrivateFieldValue<T>(this object obj, string fieldName, [AllowNull] T val, BindingFlags bindingAttr = default)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));
        Type type = obj.GetType();
        FieldInfo? fi = FindField(type, fieldName, bindingAttr == default ? (AllInstance | BindingFlags.Static) : bindingAttr);
        ThrowHelper.ThrowIfOutOfRange(fi == null, $"Field '{fieldName}' was not found in Type '{type.FullName}'.");
        fi!.SetValue(obj, val);
    }

    // --- Method Invocation ---
    /// <summary>
    /// Invokes a non-public or public instance method on the object's type hierarchy.
    /// </summary>
    /// <typeparam name="TResult">The expected return type.</typeparam>
    /// <param name="obj">The target object instance.</param>
    /// <param name="methodName">The name of the method.</param>
    /// <param name="parameters">The method arguments.</param>
    /// <returns>The value returned by the method.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="obj"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the method is not found.</exception>
    /// <exception cref="AmbiguousMatchException">Thrown if several overloads match by name.</exception>
    /// <exception cref="TargetInvocationException">Thrown if the method itself throws.</exception>
    [return: MaybeNull]
    public static TResult InvokePrivateMethod<TResult>(this object obj, string methodName, params object?[] parameters)
    {
        ThrowHelper.ThrowIfNull(obj, nameof(obj));

        MethodInfo? mi = obj.GetType().GetMethod(methodName, AllInstance);
        ThrowHelper.ThrowIfInvalidOperation(mi == null, $"Method '{methodName}' was not found in Type '{obj.GetType().FullName}'.");
        return (TResult)mi!.Invoke(obj, parameters)!;
    }

    /// <summary>
    /// Checks whether a static method with the given name exists on the type.
    /// </summary>
    /// <param name="type">The type to check.</param>
    /// <param name="methodName">The name of the method.</param>
    /// <returns><see langword="true"/> if the method exists; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="type"/> is null.</exception>
    public static bool HasStaticMethod(this Type type, string methodName)
    {
        ThrowHelper.ThrowIfNull(type, nameof(type));
        return type.GetMethod(methodName, AllStatic | BindingFlags.FlattenHierarchy) != null;
    }

    /// <summary>
    /// Invokes a parameterless public generic method with one type argument.
    /// </summary>
    /// <param name="target">The object on which to invoke the method.</param>
    /// <param name="methodName">The name of the generic method.</param>
    /// <param name="genericType">The type argument.</param>
    /// <returns>The return value of the method.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="target"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the method is not found.</exception>
    public static object? InvokeGenericMethod(this object target, string methodName, Type genericType)
    {
        ThrowHelper.ThrowIfNull(target, nameof(target));
        MethodInfo? method = target.GetType().GetMethod(methodName);
        ThrowHelper.ThrowIfInvalidOperation(method == null, $"Method '{methodName}' was not found on type '{target.GetType()}'.");
        return method!.MakeGenericMethod(genericType).Invoke(target, null);
    }

    /// <summary>
    /// Invokes a generic method with the given binding flags and arguments.
    /// </summary>
    /// <param name="target">The object on which to invoke the method.</param>
    /// <param name="methodName">The name of the generic method.</param>
    /// <param name="bindingAttr">The binding flags for the lookup.</param>
    /// <param name="genericType">The type argument.</param>
    /// <param name="parameters">The method arguments.</param>
    /// <returns>The return value of the method.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="target"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if the method is not found.</exception>
    public static object? InvokeGenericMethod(this object target, string methodName, BindingFlags bindingAttr, Type genericType, params object?[] parameters)
    {
        ThrowHelper.ThrowIfNull(target, nameof(target));
        MethodInfo? method = target.GetType().GetMethod(methodName, bindingAttr);
        ThrowHelper.ThrowIfInvalidOperation(method == null, $"Method '{methodName}' was not found on type '{target.GetType()}'.");
        return method!.MakeGenericMethod(genericType).Invoke(target, parameters);
    }

    // --- Construction & Factory ---
    /// <summary>
    /// Creates an instance of <typeparamref name="T"/> using a constructor with the given parameter types.
    /// </summary>
    /// <typeparam name="T">The type to create.</typeparam>
    /// <param name="paramTypes">The constructor parameter types.</param>
    /// <param name="paramValues">The constructor arguments.</param>
    /// <returns>The new instance.</returns>
    /// <exception cref="ArgumentNullException">Thrown if an argument array is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if no matching constructor exists.</exception>
    public static T Construct<T>(this Type[] paramTypes, object?[] paramValues)
    {
        ThrowHelper.ThrowIfNull(paramTypes, nameof(paramTypes));
        ThrowHelper.ThrowIfNull(paramValues, nameof(paramValues));
        ConstructorInfo? ci = typeof(T).GetConstructor(AllInstance, null, paramTypes, null);
        ThrowHelper.ThrowIfInvalidOperation(ci == null, $"Matching constructor for '{typeof(T).FullName}' was not found.");
        return (T)ci!.Invoke(paramValues);
    }

    /// <summary>
    /// Creates an instance of a type found in the loaded assemblies by short or full name.
    /// </summary>
    /// <param name="typeName">The short or full name of the type.</param>
    /// <param name="parameters">The constructor arguments.</param>
    /// <returns>The new instance.</returns>
    /// <exception cref="InvalidOperationException">Thrown if the type is not found.</exception>
    /// <remarks>This scans every loaded assembly on each call. A short name can match the wrong type if several share it.</remarks>
    public static object? CreateInstanceByTypeName(this string typeName, params object?[] parameters)
    {
        Type? type = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(GetLoadableTypes)
            .FirstOrDefault(t => t.Name == typeName || t.FullName == typeName);
        ThrowHelper.ThrowIfInvalidOperation(type == null, $"Type '{typeName}' was not found in the loaded assemblies.");
        return Activator.CreateInstance(type!, AllInstance, null, parameters, null);
    }

    // --- Constants & Attributes ---
    /// <summary>
    /// Finds the name of a public static field of <paramref name="containingType"/> whose value equals <paramref name="value"/>.
    /// </summary>
    /// <typeparam name="T">The type of the constant value.</typeparam>
    /// <param name="containingType">The type that declares the constants.</param>
    /// <param name="value">The value to look up.</param>
    /// <returns>The field name if found; otherwise, <see langword="null"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="containingType"/> is null.</exception>
    public static string? FindConstantName<T>(Type containingType, T value)
    {
        ThrowHelper.ThrowIfNull(containingType, nameof(containingType));

        EqualityComparer<T> comparer = EqualityComparer<T>.Default;
        foreach (FieldInfo field in containingType.GetFields(BindingFlags.Static | BindingFlags.Public))
        {
            if (field.FieldType != typeof(T))
            {
                continue;
            }

            object? fieldValue = field.GetValue(null);
            if (fieldValue is T typedFieldValue && comparer.Equals(value, typedFieldValue))
            {
                return field.Name;
            }
        }

        return null;
    }

    /// <summary>
    /// Gets the first attribute of type <typeparamref name="TAttribute"/> declared on an enum value's field.
    /// </summary>
    /// <typeparam name="TAttribute">The attribute type.</typeparam>
    /// <param name="value">The enum value.</param>
    /// <returns>The attribute, or <see langword="null"/> if none is found.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="value"/> is null.</exception>
    /// <exception cref="InvalidOperationException">Thrown if more than one such attribute is declared.</exception>
    public static TAttribute? GetAttribute<TAttribute>(this Enum value) where TAttribute : Attribute
    {
        ThrowHelper.ThrowIfNull(value, nameof(value));
        Type enumType = value.GetType();
        string? name = Enum.GetName(enumType, value);
        if (name == null)
        {
            return null;
        }

        return enumType.GetField(name)?.GetCustomAttributes(false).OfType<TAttribute>().SingleOrDefault();
    }

    /// <summary>
    /// Gets all attributes declared on an enum value's field.
    /// </summary>
    /// <param name="value">The enum value.</param>
    /// <returns>The attributes, or an empty array if none exist.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="value"/> is null.</exception>
    public static object[] GetAttributes(this Enum value)
    {
        ThrowHelper.ThrowIfNull(value, nameof(value));
        Type enumType = value.GetType();
        string? name = Enum.GetName(enumType, value);
        if (name == null)
        {
            return Array.Empty<object>();
        }

        return enumType.GetField(name)?.GetCustomAttributes(false) ?? Array.Empty<object>();
    }

    /// <summary>
    /// Subscribes a static method to an event by creating a delegate of the event's handler type.
    /// </summary>
    /// <param name="info">The event metadata.</param>
    /// <param name="target">The object that raises the event.</param>
    /// <param name="method">The static handler method. It must be compatible with the event's delegate signature.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="info"/> or <paramref name="method"/> is null.</exception>
    /// <remarks>Does nothing if the event has no handler type. An instance method throws <see cref="ArgumentException"/> because the delegate is created without a target.</remarks>
    public static void AddEventHandler(this EventInfo info, object target, MethodInfo method)
    {
        ThrowHelper.ThrowIfNull(info, nameof(info));
        ThrowHelper.ThrowIfNull(method, nameof(method));

        if (info.EventHandlerType != null)
        {
            info.AddEventHandler(target, Delegate.CreateDelegate(info.EventHandlerType, null, method));
        }
    }

    // --- Type Analysis ---
    /// <summary>
    /// Checks whether a type is a numeric primitive or <see cref="BigInteger"/>. Nullable numeric types count as numeric.
    /// </summary>
    /// <param name="type">The type to check.</param>
    /// <returns><see langword="true"/> if numeric; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="type"/> is null.</exception>
    public static bool IsNumeric(this Type type)
    {
        ThrowHelper.ThrowIfNull(type, nameof(type));
        return NumericTypes.Contains(Nullable.GetUnderlyingType(type) ?? type);
    }

    /// <summary>
    /// Checks whether a type is <see cref="Nullable{T}"/>.
    /// </summary>
    /// <param name="type">The type to inspect.</param>
    /// <returns><see langword="true"/> if nullable value type; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="type"/> is null.</exception>
    public static bool IsNullableValueType(this Type type)
    {
        ThrowHelper.ThrowIfNull(type, nameof(type));
        return Nullable.GetUnderlyingType(type) != null;
    }

    /// <summary>
    /// Gets the underlying type, handling nullable types.
    /// </summary>
    /// <param name="type">The type to analyze; must not be null.</param>
    /// <returns>The underlying type for Nullable&lt;T&gt;; otherwise the type itself.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="type"/> is null.</exception>
    public static Type GetUnderlyingType(this Type type)
    {
        ThrowHelper.ThrowIfNull(type, nameof(type));

        var nullableType = Nullable.GetUnderlyingType(type);
        return nullableType ?? type;
    }

    /// <summary>
    /// Checks whether a runtime type is a reference type or a nullable value type.
    /// </summary>
    /// <remarks>A <see cref="Type"/> cannot distinguish <c>string</c> from <c>string?</c>.</remarks>
    /// <param name="type">The runtime type to inspect.</param>
    /// <returns>True for non-value types and constructed <see cref="Nullable{T}"/> types.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="type"/> is null.</exception>
    public static bool CanBeNull(this Type type)
    {
        ThrowHelper.ThrowIfNull(type, nameof(type));
        return !type.IsValueType || Nullable.GetUnderlyingType(type) is not null;
    }

    /// <summary>
    /// Checks whether a type is a value type that is neither primitive nor an enum.
    /// </summary>
    /// <param name="type">The type to check.</param>
    /// <returns><see langword="true"/> if it is a non-primitive struct; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="type"/> is null.</exception>
    public static bool IsValueTypeNonPrimitive(this Type type)
    {
        ThrowHelper.ThrowIfNull(type, nameof(type));
        return type.IsValueType && !type.IsEnum && !type.IsPrimitive;
    }

    /// <summary>
    /// Checks whether a type is <see cref="List{T}"/> of a non-primitive struct.
    /// </summary>
    /// <param name="type">The type to check.</param>
    /// <returns><see langword="true"/> if it is a list of structs; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="type"/> is null.</exception>
    public static bool IsGenericListOfStructs(this Type type)
    {
        ThrowHelper.ThrowIfNull(type, nameof(type));
        return type.IsGenericType &&
               type.GetGenericTypeDefinition() == typeof(List<>) &&
               type.GetGenericArguments()[0].IsValueTypeNonPrimitive();
    }

    // --- Runtime & Disposal ---
    /// <summary>
    /// Checks whether a <see cref="Socket"/> has been disposed, using its internal <c>CleanedUp</c> flag.
    /// </summary>
    /// <param name="s">The socket to check.</param>
    /// <returns><see langword="true"/> if disposed; otherwise, <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="s"/> is null.</exception>
    /// <remarks>This relies on a private runtime member and may change between versions. If it is not found, the method returns <see langword="false"/>.</remarks>
    public static bool SocketIsDisposed(this Socket s)
    {
        ThrowHelper.ThrowIfNull(s, nameof(s));
        PropertyInfo? prop = s.GetType().GetProperty("CleanedUp", BindingFlags.Instance | BindingFlags.NonPublic);
        return prop?.GetValue(s) as bool? ?? false;
    }

    /// <summary>
    /// Checks whether a <see cref="CancellationTokenSource"/> has been disposed, using its internal state.
    /// </summary>
    /// <param name="tokenSource">The token source to check.</param>
    /// <returns><see langword="true"/> if disposed or <see langword="null"/>; otherwise, <see langword="false"/>.</returns>
    /// <remarks>This relies on a private runtime member. If it is not found, the method returns <see langword="false"/>.</remarks>
    public static bool IsDisposed(this CancellationTokenSource? tokenSource)
    {
        if (tokenSource == null)
        {
            return true;
        }

        PropertyInfo? prop = tokenSource.GetType().GetProperty("IsDisposed", BindingFlags.Instance | BindingFlags.NonPublic);
        return prop?.GetValue(tokenSource) as bool? ?? false;
    }

    // --- Property Copying & Reset ---
    /// <summary>
    /// Copies readable public instance properties to writable public properties with the same name on the target.
    /// </summary>
    /// <param name="source">The object to copy from.</param>
    /// <param name="target">The object to copy to.</param>
    /// <remarks>Does nothing if either object is null. Indexers are skipped, and a property is copied only if the target type is assignable from the source type.</remarks>
    public static void CopyPropertiesTo(this object? source, object? target)
    {
        if (source == null || target == null)
        {
            return;
        }

        Type targetType = target.GetType();
        IEnumerable<PropertyInfo> sourceProps = source.GetType()
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.GetIndexParameters().Length == 0);

        foreach (PropertyInfo sp in sourceProps)
        {
            PropertyInfo? tp = targetType.GetProperty(sp.Name, BindingFlags.Public | BindingFlags.Instance);
            if (tp != null && tp.CanWrite && tp.GetIndexParameters().Length == 0 && tp.PropertyType.IsAssignableFrom(sp.PropertyType))
            {
                tp.SetValue(target, sp.GetValue(source));
            }
        }
    }

    /// <summary>
    /// Resets public read-write instance properties to the values produced by a new instance of <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type, which must have a public parameterless constructor.</typeparam>
    /// <param name="currentInstance">The instance to reset.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="currentInstance"/> is null.</exception>
    public static void ResetProperties<T>(this T currentInstance) where T : class, new()
    {
        ThrowHelper.ThrowIfNull(currentInstance, nameof(currentInstance));

        T defaultInstance = new T();
        IEnumerable<PropertyInfo> properties = typeof(T)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanWrite && p.CanRead && p.GetIndexParameters().Length == 0);

        foreach (PropertyInfo prop in properties)
        {
            prop.SetValue(currentInstance, prop.GetValue(defaultInstance));
        }
    }

    // --- Helpers ---
    private static FieldInfo? FindField(Type? type, string fieldName, BindingFlags flags)
    {
        while (type != null)
        {
            FieldInfo? fi = type.GetField(fieldName, flags | BindingFlags.DeclaredOnly);
            if (fi != null)
            {
                return fi;
            }

            type = type.BaseType;
        }

        return null;
    }

    private static IEnumerable<Type> GetLoadableTypes(Assembly assembly)
    {
        try
        {
            return assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            return ex.Types.OfType<Type>();
        }
    }
    #endregion
}
