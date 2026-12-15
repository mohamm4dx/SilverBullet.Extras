# Public API · 1.0.0

[Documentation](README.md) · [Examples](GUIDE.md) · [JSON contracts](JSON.md)

Use `using SilverBullet.Extras;`. Groups follow source folders, not namespaces. Signatures show declared public and protected members, not inherited or compiler-generated members. See the linked source for attributes, implementation details and platform requirements. Both assemblies include XML documentation for IntelliSense.

- [Attributes](#attributes) — `CommandAttribute`, `FilterTypeAttribute`, `IgnoreAttribute`, `PropertyDependsOnAttribute`
- [Collections](#collections) — `ObservableHashSet<T>`
- [Concurrency](#concurrency) — `AsyncLocker`, `AsyncReadWriteLock`, `AsyncSemaphoreLock`, `FilePathLocker`, `LazyQueue<T>`
- [Converters](#converters) — `EnglishNumberConverter`, `EnglishWordsToNumberConverter`, `INumberToWordsConverter`, `IWordsToNumberConverter`, `NumberToWordsConverter`, `PersianNumberConverter`, `PersianWordsToNumberConverter`, `SizeConverter`, `TimeConstants`, `TimeConverter`, `TimeUnit`, `WordsToNumberConverter`
- [ErrorHandling](#errorhandling) — `ErrorInfo`, `ErrorPolicy`, `IParsingErrorHandler`, `ThrowHelper`
- [Exceptions](#exceptions) — `SubstringException`
- [Extensions](#extensions) — `ArrayExtensions`, `CollectionExtensions`, `ColorExtensions`, `DictionaryExtensions`, `EnumerableExtensions`, `EnumExtensions`, `ErrorPolicyExtensions`, `GZipExtensions`, `HttpMessageHandlerExtensions`, `ImageExtensions`, `JsonExtensions`, `LinqExtensions`, `ListExtensions`, `MathExtensions`, `NativeExtensions`, `ObjectExtensions`, `ParseRef<T>`, `PathExtensions`, `ReflectionExtensions`, `StreamExtensions`, `StringBuilderExtensions`, `StringExtensions`, `TaskExtensions`, `UriExtensions`
- [Interop](#interop) — `NativeMethods.Windows.EnumWindowProc`, `NativeMethods`, `NativeMethods.Windows.POINT`, `NativeMethods.Windows.RECT`, `SafeLibdlHandle`, `SafeWin32LibraryHandle`, `NativeMethods.Unix`, `NativeMethods.Windows`
- [Logging](#logging) — `DefaultLogger`, `EventId`, `ILogEntry`, `ILogger`, `ILogger<TCategoryName>`, `LogEntry`, `LogLevel`, `TraceLogger`
- [Networking](#networking) — `CookieUtils`, `HostUtils`, `HttpUtils`, `MIMEWordParser`, `PortUtils`, `Rfc2231Parser`, `Rfc2822DateTime`, `SocksProtocolConstants`
- [Numerics](#numerics) — `BitMath`, `BitOperations`, `BitPacking`, `Bitwise`, `FakeRNG`, `Randomizer`
- [Runtime](#runtime) — `DisposableBase`, `OpSysUtils`, `ProcessUtils`, `ReflectionCache`, `ResourceUtils`
- [Security](#security) — `Apop`, `CramMd5`, `HardwareFingerprint`, `SecurityUtils`
- [Serialization](#serialization) — `AbstractConverter<TReal, TAbstract>`, `ConcreteTypeConverter<TConcrete>`, `CustomDateTimeConverter`, `InterfaceConverter<TInterface, TConcrete>`, `InterfaceConverterFactory<TInterface, TImplementation>`, `JsonCreationConverter<T>`, `JsonIncludePrivateAttribute`, `KnownTypeConverter`, `LowercasePropertyNamesContractResolver`, `PrivateContractResolver`, `SerializerUtils`
- [Text](#text) — `Base64`, `StringBuilderPool.BuilderScope`, `EncodingCatalog`, `EncodingResolver`, `EncodingResolver.FallbackDecoderDelegate`, `LocalizedText`, `LocalizedTextBinding`, `StringTransformation`, `QuotedPrintable`, `RegexPatternUtils`, `ScriptUtils`, `StringBuilderPool`, `StringConstants`

## Attributes

### `CommandAttribute`

Represents a custom attribute that associates a command string with an enum value.

[Source](../src/Attributes/CommandAttribute.cs) · Class

```csharp
CommandAttribute(string command)
string Command { get; }
```

### `FilterTypeAttribute`

Specifies the filter type or types associated with an enumeration or field.

[Source](../src/Attributes/FilterTypeAttribute.cs) · Class

```csharp
FilterTypeAttribute(Type type)
FilterTypeAttribute(Type[] types)
readonly Type? Type
readonly Type[]? Types
```

### `IgnoreAttribute`

Marks properties, fields, or parameters that should be ignored.

[Source](../src/Attributes/IgnoreAttribute.cs) · Class

```csharp
IgnoreAttribute(Type type)
IgnoreAttribute(Type[] types)
readonly Type? Type
readonly Type[]? Types
```

### `PropertyDependsOnAttribute`

Specifies that a property change depends on other properties.

[Source](../src/Attributes/PropertyDependsOnAttribute.cs) · Class

```csharp
PropertyDependsOnAttribute(string dependsOnProperty)
readonly string Dependence
```

## Collections

### `ObservableHashSet<T>`

Represents a collection with no duplicate elements that provides notifications when items get added, removed, or when the whole list is refreshed.

[Source](../src/Collections/ObservableHashSet.cs) · Class

```csharp
ObservableHashSet()
ObservableHashSet(Func<ObservableHashSet<T>, T, bool>? comparer)
ObservableHashSet(IEnumerable<T>? collection, Func<ObservableHashSet<T>, T, bool>? comparer = null)
Func<ObservableHashSet<T>, T, bool>? Comparer { get; }
override void InsertItem(int index, T item)
override void SetItem(int index, T item)
override void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
override void ClearItems()
```

## Concurrency

### `AsyncLocker`

Provides a mechanism for managing named asynchronous and synchronous locks.

[Source](../src/Concurrency/AsyncLocker.cs) · Class

```csharp
Task AcquireAsync(string key, CancellationToken cancellationToken = default(CancellationToken))
Task AcquireAsync(Type classType, string methodName, CancellationToken cancellationToken = default(CancellationToken))
Task LockAsync(string key, Func<Task> worker, CancellationToken cancellationToken = default(CancellationToken))
Task<T> LockAsync<T>(string key, Func<Task<T>> worker, CancellationToken cancellationToken = default(CancellationToken))
Task LockAsync(Type classType, string methodName, Func<Task> worker, CancellationToken cancellationToken = default(CancellationToken))
void Acquire(string key, CancellationToken cancellationToken = default(CancellationToken))
void Acquire(Type classType, string methodName, CancellationToken cancellationToken = default(CancellationToken))
void Lock(string key, Action worker, CancellationToken cancellationToken = default(CancellationToken))
T Lock<T>(string key, Func<T> worker, CancellationToken cancellationToken = default(CancellationToken))
void Lock(Type classType, string methodName, Action worker, CancellationToken cancellationToken = default(CancellationToken))
void Release(string key)
void Release(Type classType, string methodName)
override void Dispose(bool disposing)
```

### `AsyncReadWriteLock`

Synchronizes access to a resource: multiple readers may hold the lock together, while a writer holds it exclusively.

[Source](../src/Concurrency/AsyncReadWriteLock.cs) · Class

```csharp
void EnterReadLock(CancellationToken cancellationToken = default(CancellationToken))
Task EnterReadLockAsync(CancellationToken cancellationToken = default(CancellationToken))
void EnterWriteLock(CancellationToken cancellationToken = default(CancellationToken))
Task EnterWriteLockAsync(CancellationToken cancellationToken = default(CancellationToken))
void ExitReadLock()
void ExitWriteLock()
override void Dispose(bool disposing)
```

### `AsyncSemaphoreLock`

An asynchronous exclusive lock that wraps `System.Threading.SemaphoreSlim` and supports the 'using' syntax.

[Source](../src/Concurrency/AsyncSemaphoreLock.cs) · Class

```csharp
Task<IDisposable> LockAsync(CancellationToken cancellationToken = default(CancellationToken))
Task LockAsync(Func<Task> worker, CancellationToken cancellationToken = default(CancellationToken))
Task<T> LockAsync<T>(Func<Task<T>> worker, CancellationToken cancellationToken = default(CancellationToken))
IDisposable Lock(CancellationToken cancellationToken = default(CancellationToken))
override void Dispose(bool disposing)
```

### `FilePathLocker`

A static, thread-safe registry of `AsyncReadWriteLock` instances keyed by file name.

[Source](../src/Concurrency/FilePathLocker.cs) · Class

```csharp
static AsyncReadWriteLock GetHandle(string fileName)
static void ReleaseHandle(string fileName)
```

### `LazyQueue<T>`

A simple thread-safe queue whose dequeue operations wait until an item is available.

[Source](../src/Concurrency/LazyQueue.cs) · Class

```csharp
int Count { get; }
Task EnqueueAsync(T value, CancellationToken cancellationToken = default(CancellationToken))
void Enqueue(T value)
Task<T> DequeueAsync(CancellationToken cancellationToken = default(CancellationToken))
T Dequeue()
override void Dispose(bool disposing)
```

## Converters

### `EnglishNumberConverter`

Converts numbers to words in English.

[Source](../src/Converters/Numbers/EnglishNumberConverter.cs) · Class

```csharp
string Convert(long number)
```

### `EnglishWordsToNumberConverter`

Implements the strategy to convert English number words (e.g., "one hundred and fifty") into their corresponding numeric values (long).

[Source](../src/Converters/Numbers/EnglishWordsToNumberConverter.cs) · Class

```csharp
long Convert(string words)
```

### `INumberToWordsConverter`

Defines the contract for converting numeric values into their word representation.

[Source](../src/Converters/Numbers/INumberToWordsConverter.cs) · Interface

```csharp
string Convert(long number)
```

### `IWordsToNumberConverter`

Defines a strategy for converting word representations of numbers (e.g., "one hundred") into their corresponding numeric values.

[Source](../src/Converters/Numbers/IWordsToNumberConverter.cs) · Interface

```csharp
long Convert(string words)
```

### `NumberToWordsConverter`

Provides functionality to convert numbers into words across multiple languages.

[Source](../src/Converters/Numbers/NumberToWordsConverter.cs) · Class

```csharp
static void Register(string cultureCode, INumberToWordsConverter converter)
static string ToWords(this long number, string cultureCode = "en")
static string ToWords(this int number, string cultureCode = "en")
```

### `PersianNumberConverter`

Converts numbers to words in Persian (Farsi).

[Source](../src/Converters/Numbers/PersianNumberConverter.cs) · Class

```csharp
string Convert(long number)
```

### `PersianWordsToNumberConverter`

Implements the strategy to convert Persian number words (e.g., "صد و بیست و سه") into their corresponding numeric values (long).

[Source](../src/Converters/Numbers/PersianWordsToNumberConverter.cs) · Class

```csharp
long Convert(string words)
```

### `SizeConverter`

Converts size strings such as "104 kB" to byte counts and formats byte counts as readable sizes.

[Source](../src/Converters/SizeConverter.cs) · Class

```csharp
static long ToBytes(string value)
static string ToReadableSize(long byteCount, bool outputBits = false, bool binaryUnit = false, int decimalPlaces = 2)
```

### `TimeConstants`

A static utility class containing globally accessible, read-only constant values that define key time intervals (in seconds) for standardized calculations throughout the application logic.

[Source](../src/Converters/TimeConstants.cs) · Class

```csharp
const int Second
const int Minute
const int Hour
const int Day
const int Month
```

### `TimeConverter`

Provides methods to work with dates and times.

[Source](../src/Converters/TimeConverter.cs) · Class

```csharp
const string ToUnixTimeMethodName
const string FromUnixTimeMethodName
static long ToUnixTimeSeconds(this DateTime dateTime)
static long ToUnixTimeMilliseconds(this DateTime dateTime)
static long ToUnixTimeMicroseconds(this DateTime dateTime)
static long ToUnixTimeNanoseconds(this DateTime dateTime)
static DateTime ToDateTime(this string time, string format)
static DateTime ToDateTime(this double unixTime)
static DateTime ToDateTimeUtc(this long unixTime, bool isMilliseconds = false)
static string ToISO8601(this DateTime dateTime)
static DateTime FromUnixTimeSeconds(this long unixTime)
static DateTime FromUnixTimeMilliseconds(this long unixTime)
static DateTime FromUnixTimeMicroseconds(this long unixTime)
static DateTime FromUnixTimeNanoseconds(this long unixTime)
static string ToRelativeTime(this DateTime date)
static string ToRelativeTime(this DateTime old, DateTime now)
static string ToSolarDate(string gregorianDate, string format)
static string ToSolarDate(this DateTime gregorianDate, string format)
static long ToUnixTime(this DateTime dateTime, TimeUnit unit)
static DateTime FromUnixTime(long unixTime, TimeUnit unit)
```

### `TimeUnit`

Represents the different units of time that can be used for Unix time calculations.

[Source](../src/Converters/TimeUnit.cs) · Enum

```csharp
Seconds = 0
Milliseconds = 1
Microseconds = 2
Nanoseconds = 3
```

### `WordsToNumberConverter`

A static facade that maps culture codes to word-to-number converter strategies and runs the matching one.

[Source](../src/Converters/Numbers/WordsToNumberConverter.cs) · Class

```csharp
static void Register(string cultureCode, IWordsToNumberConverter converter)
static long ToNumber(this string words, string cultureCode = "en")
```

## ErrorHandling

### `ErrorInfo`

Represents detailed error information for any operation, including message, timestamp, error code, and exception.

[Source](../src/ErrorHandling/ErrorInfo.cs) · Struct

```csharp
ErrorInfo(Exception exception, int? errorCode = null)
ErrorInfo(Exception exception, string? description, string? failedToBeParsed = null, int? errorCode = null)
bool IsFaulty { get; }
string? Message { get; }
DateTime OccurredAt { get; set; }
int? ErrorCode { get; set; }
Exception? Exception { get; }
string? FailedToBeParsed { get; }
string? Description { get; set; }
bool Equals(ErrorInfo other)
override bool Equals(object? obj)
override int GetHashCode()
override string ToString()
static bool operator ==(ErrorInfo left, ErrorInfo right)
static bool operator !=(ErrorInfo left, ErrorInfo right)
```

### `ErrorPolicy`

Chooses how a reader, writer or schema reacts when input is invalid.

[Source](../src/ErrorHandling/ErrorPolicy.cs) · Enum

```csharp
Throw = 0
Keep = 1
Reset = 2
```

### `IParsingErrorHandler`

Implementations are passed to computations that can throw parsing errors, so that an error is handled without stopping the computation.

[Source](../src/ErrorHandling/IParsingErrorHandler.cs) · Interface

```csharp
void HandleError(ErrorInfo error)
void NotifyUser(ErrorInfo error)
void SetErrorCallback(Action<ErrorInfo>? callback)
```

### `ThrowHelper`

Creates and throws common exceptions with standard messages.

[Source](../src/ErrorHandling/ThrowHelper.cs) · Class

```csharp
static void ThrowIf<TException>(bool condition, string message) where TException : Exception
static void ThrowIf<TException>(bool condition, params object?[] args) where TException : Exception
static void Throw<TException>(string message) where TException : Exception
static void Throw<TException>(params object?[] args) where TException : Exception
static void ThrowIfFalse(bool condition, string message = "Expected the condition to be true.", Exception? innerException = null)
static void ThrowIfInvalidOperation(bool condition, string message = "The operation is not valid in the current state.", Exception? innerException = null)
static void ThrowIfInvalidArgument(bool condition, string message, string? paramName = null, Exception? innerException = null)
static void ThrowIfNotSupported(bool condition, string message, Exception? innerException = null)
static void ThrowIfInvalidFormat(bool condition, string message, Exception? innerException = null)
static void ThrowIfInvalidCast(bool condition, string message)
static void ThrowIfInvalidData(bool condition, string message)
static void ThrowIfCryptographic(bool condition, string message, Exception? innerException = null)
static void ThrowIfUnauthorized(bool isUnauthorized, string message = "Access to the requested resource is denied for security reasons.", Exception? innerException = null)
static void ThrowIfDisposed(bool disposed, string? paramName = null)
static void ThrowIfFileNotFound(bool condition, string message, Exception? innerException = null)
static void ThrowIfDirectoryNotFound(bool condition, string message, Exception? innerException = null)
static void ThrowIfEndOfStream(bool condition, string message, Exception? innerException = null)
static void ThrowIfTimeout(bool condition, string message, Exception? innerException = null)
static void ThrowIfOverflow(bool condition, string message, Exception? innerException = null)
static void ThrowIfKeyNotFound(bool condition, string message, Exception? innerException = null)
static void ThrowIfPlatformNotSupported(bool condition, string message, Exception? innerException = null)
static void ThrowIfNull(object? argument, string? paramName = null)
static void ThrowIfNullOrWhiteSpace(string? argument, string message = "Parameter {0} cannot be null or whitespace.", string? paramName = null, Exception? innerException = null)
static void ThrowIfNullOrEmpty(string? value, string message = "Parameter {0} cannot be null or empty.", string? paramName = null, Exception? innerException = null)
static void ThrowIfNullOrEmpty<T>(IEnumerable<T>? collection, string? paramName = null, Exception? innerException = null)
static void ThrowIfEmpty<T>(ICollection<T>? collection, string? paramName = null)
static void ThrowIfDefault<T>(T value, string? paramName = null, Exception? innerException = null) where T : struct
static void ThrowIfEquals<T>(T value, T invalidValue, string message = "Value matches a disallowed value.", string? paramName = null, Exception? innerException = null)
static void ThrowIfNotEqual<T>(T value, T expected, string message = "Value does not match the expected value.", string? paramName = null, Exception? innerException = null)
static void ThrowIfStartsWith(string? value, string startValue, string? paramName = null, Exception? innerException = null)
static void ThrowIfNotOneOf<T>(T value, IEnumerable<T> validValues, string? paramName = null, string? message = null)
static void ThrowIfLongerThan(int length, int maxLength, string message = "Parameter {0} must be no more than {1} characters long.", string? paramName = null, Exception? innerException = null)
static void ThrowIfBoundsInvalid(Array? value, int offset, int count, string? paramName = null)
static void ThrowIfLengthInvalid(Array? value, int minimum, int maximum, string? paramName = null)
static void ThrowIfOutOfRange<T>(T value, T min, T max, string message = "Parameter {0} must be between {1} and {2}.", string? paramName = null) where T : IComparable<T>
static void ThrowIfOutOfRange(bool condition, string message, string? paramName = null)
static void ThrowIfNegative(double value, string? paramName = null)
static void ThrowIfNegativeOrZero(double value, string? paramName = null)
static void ThrowIfZero(double value, string? paramName = null)
static void ThrowIfNaN(double value, string? paramName = null)
static void ThrowIfInfinity(double value, string? paramName = null)
static void ThrowIfNotFinite(double value, string? paramName = null)
static void ThrowIfLessThan<T>(T value, T limit, string? paramName = null) where T : IComparable<T>
static void ThrowIfLessThanOrEqual<T>(T value, T limit, string? paramName = null) where T : IComparable<T>
static void ThrowIfGreaterThan<T>(T value, T limit, string? paramName = null) where T : IComparable<T>
static void ThrowIfGreaterThanOrEqual<T>(T value, T limit, string? paramName = null) where T : IComparable<T>
static void ThrowIfInvalidPort(int port, string? paramName = null)
static void ThrowIfInvalidEnum<T>(T value, string? paramName = null) where T : struct, Enum
static void ThrowIfInvalidUri(string? uri, string? paramName = null)
static void ThrowIfInvalidIpAddress(string? ipAddress, string? paramName = null)
static void ThrowIfInvalidGuid(Guid guid, string? paramName = null)
static void ThrowIfDateTimeIsPast(DateTime dateTime, string? paramName = null, DateTime? now = null)
static void ThrowIfFileNotFound(FileInfo? file, string message, Exception? innerException = null)
static void ThrowIfOutsideCurrentDirectory(this string path)
static void ThrowIfOutsideCurrentDirectory(this FileInfo fileInfo)
static void ThrowArgumentNull(string? paramName)
static void ThrowArgument(string message, string? paramName = null, Exception? innerException = null, params object[] args)
static void ThrowArgumentOutOfRange(string message, string? paramName, params object[] args)
static void ThrowInvalidOperation(string? message = null, Exception? innerException = null)
static void ThrowOperationCanceled(string? message = null, Exception? innerException = null)
static void ThrowNotSupported(string? message = null, Exception? innerException = null)
static void ThrowInvalidCast(string message, Exception? innerException = null)
static void ThrowInvalidData(string message)
static void ThrowInvalidFormat(string message, Exception? innerException = null)
static void ThrowNotImplemented(string method, string parameterType, Type type)
static void ThrowCryptographic(string message, Exception? innerException = null)
static NullReferenceException NullReference(string message, Exception? innerException = null)
static NotImplementedException NotImplemented(string method, string parameterType, Type type)
static InvalidOperationException InvalidOperation(string? message, Exception? innerException = null)
static NotSupportedException NotSupported(string? message, Exception? innerException = null)
static ArgumentException Argument(string message, string? paramName = null, Exception? innerException = null, params object[] args)
static ArgumentOutOfRangeException ArgumentOutOfRange(string message, string? paramName, params object[] args)
static InvalidCastException InvalidCast(string message, Exception? innerException = null)
static InvalidCastException InvalidCast(string message, int errorCode)
```

## Exceptions

### `SubstringException`

Exception indicating that one or more substrings could not be found between two substrings.

[Source](../src/Exceptions/SubstringException.cs) · Class

```csharp
SubstringException()
SubstringException(string message)
SubstringException(string message, Exception innerException)
```

## Extensions

### `ArrayExtensions`

Provides extension methods for arrays.

[Source](../src/Extensions/ArrayExtensions.cs) · Class

```csharp
static byte[] Combine(params byte[][] arrays)
static byte[] Combine(this byte[] firstArray, byte[] secondArray)
static string ToReadableByteArray(this byte[] bytes, string begin = "{", string end = "}")
static bool Add<T>(ref T[] array, T item, bool distinct = true)
static bool Add<T>(this T[] array, T item, out T[] outArray, bool distinct = true)
static T[] Add<T>(this T[] array, T item, bool distinct = true)
static bool Remove<T>(ref T[] array, T item, bool distinct = true)
static bool Remove<T>(this T[] array, T item, out T[] outArray, bool distinct = true)
static T[] Remove<T>(this T[] array, T item, bool distinct = true)
static byte[] ToByteArray(this string hex)
static bool AreEqual<T>(T[] firstArray, T[] secondArray)
static int NullTerminatedLength(this byte[] buffer, int maxLength)
static byte[] TruncateAndCopy(this byte[] buffer, int maxLength)
static string ToHex(this byte[] bytes)
static string ToBase64(this byte[] bytes)
static byte[] GetPortBytes(this int port)
static byte[]? Merge(this byte[]? first, byte[]? second)
```

### `CollectionExtensions`

Provides extension methods for collections.

[Source](../src/Extensions/CollectionExtensions.cs) · Class

```csharp
static int RemoveWhere<T>(this ICollection<T> collection, Predicate<T> match)
static Task<int> RemoveWhereAsync<T>(this ICollection<T> collection, Func<T, Task<bool>> match)
static bool ContainsKey(this NameValueCollection collection, string key)
```

### `ColorExtensions`

A static class that provides extension methods for working with colors.

[Source](../src/Extensions/ColorExtensions.cs) · Class

```csharp
static Color MedianColor(Color[] colors)
static Color GrayTone(int darkness)
static Color WithAlpha(this Color color, double opacity)
static Color Invert(this Color color)
static Color AdjustBrightness(this Color color, double factor)
static Color Blend(Color colorA, Color colorB, double amountA)
static Color GradientColor(Color startColor, Color endColor, double blendFactor)
static Color MultiGradientColor(this Color[] colors, double blendFactor)
static Color LinearGradient(Color colorA, Color colorB, double ratio)
static Color LinearGradient(IReadOnlyList<(Color color, double weight)> colorsAndWeights)
```

### `DictionaryExtensions`

Provides extension methods for dictionaries.

[Source](../src/Extensions/DictionaryExtensions.cs) · Class

```csharp
static Dictionary<TKey, TValue> Merge<TKey, TValue>(this Dictionary<TKey, TValue> dictA, Dictionary<TKey, TValue> dictB) where TKey : notnull where TValue : class
static Dictionary<TKey, TValue> Clone<TKey, TValue>(this Dictionary<TKey, TValue> original) where TKey : notnull where TValue : class
static TKey GetKeyByValue<TKey, TValue>(this Dictionary<TKey, TValue> dict, TValue val) where TKey : notnull
static TValue GetValueByKey<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key) where TKey : notnull
static bool RemoveByValue<TKey, TValue>(this Dictionary<TKey, TValue> dict, TValue value, bool throwException = false) where TKey : notnull
static Dictionary<TKey, TValue> CastDictionary<TKey, TValue>(this IDictionary dictionary) where TKey : notnull
static IDictionary<string, object>? ToStronglyTypedDictionary(this IDictionary<string, object>? source)
static Dictionary<object, object> ToObjectDictionary(this IDictionary? dict)
```

### `EnumerableExtensions`

Provides extension methods for the `System.Collections.Generic.IEnumerable`1` interface, allowing for easier manipulation and export of collections.

[Source](../src/Extensions/EnumerableExtensions.cs) · Class

```csharp
static void SaveToFile<T>(this IEnumerable<T> items, string fileName, Func<T, string> mapping)
static string SeparateWith<T>(this IEnumerable<T> items, Func<T, string> mapping, string separator = ",")
static string ToString<T>(this IEnumerable<T> items, Func<T, string> mapping)
static Task ForEachAsync<T>(this IEnumerable<T> source, int maxDegreeOfParallelism, Func<T, CancellationToken, Task> body, CancellationToken cancellationToken = default(CancellationToken))
```

### `EnumExtensions`

Provides extension methods for enums.

[Source](../src/Extensions/EnumExtensions.cs) · Class

```csharp
static string GetDescription(this Enum enumObj)
static object? GetCustomAttribute(this Enum enumObj, Type attribute)
static TAttribute? GetCustomAttribute<TAttribute>(this Enum enumObj) where TAttribute : Attribute
static string ToDescription<TEnum>(this TEnum enumValue) where TEnum : struct, Enum
static TEnum FromDescription<TEnum>(this string value) where TEnum : struct, Enum
static T ToEnumFlags<T>(this List<string> enumFlagsAsList) where T : struct, Enum
static T ToEnumFlags<T>(this IEnumerable<T> enumFlagsAsList) where T : struct, Enum
static T ToEnum<T>(this string value, T defaultEnum, bool ignoreCase = true) where T : struct, Enum
static T ToEnum<T>(this string value, bool ignoreCase = true) where T : struct, Enum
static T? GetAttributeOfType<T>(this Enum value) where T : Attribute
static T? GetAttributeOfType<TEnum, T>(this TEnum value) where TEnum : struct, Enum where T : Attribute
static bool HasMultipleFlags<TValue>(this TValue flags) where TValue : Enum
static string GetDisplayName<TEnum>(this TEnum value) where TEnum : struct, Enum
static string EnumToString(this Enum type)
static string EnumToString(object? primaryType, object? subType, string separator = ": ")
```

### `ErrorPolicyExtensions`

Applies an `ErrorPolicy` to any fallible operation.

[Source](../src/Extensions/ErrorPolicyExtensions.cs) · Class

```csharp
static T Run<T>(this ErrorPolicy policy, Func<T> attempt, Action? rollback, T current, T reset, Func<Exception, bool>? shouldHandle = null)
static T Run<T>(this ErrorPolicy policy, ref string input, ParseRef<T> parser, T current, T reset, Func<Exception, bool>? shouldHandle = null)
```

### `GZipExtensions`

Compresses UTF-8 text to GZip bytes and decodes it with optional output limits.

[Source](../src/Extensions/GZipExtensions.cs) · Class

```csharp
static void CopyTo(Stream src, Stream dest)
static byte[] Zip(this string str)
static string Unzip(this byte[] bytes)
static string Unzip(this byte[] bytes, int maxBytes)
```

### `HttpMessageHandlerExtensions`

Extension methods for working with `System.Net.Http.HttpMessageHandler`.

[Source](../src/Extensions/HttpMessageHandlerExtensions.cs) · Class

```csharp
static HttpMessageHandler GetMostInnerHandler(this HttpMessageHandler self)
```

### `ImageExtensions`

Provides extension methods for images.

[Source](../src/Extensions/ImageExtensions.cs) · Class

```csharp
static readonly List<string> AllowedExtensions
static string ToBase64(string path)
static Bitmap ChangePixelFormat(this Image image, PixelFormat pixelFormat)
static MemoryStream ToMemoryStream(this Bitmap bmp)
static byte[] ToByteArray(this Image image, ImageFormat? format = null)
static byte[] ToBytes(this Bitmap image)
static Bitmap Base64ToBmp(this string input)
static Bitmap CreateNonIndexed(this Bitmap bmp)
static string ToBase64(this Bitmap bmp)
static Stream GetStream(string url)
static Task<Stream> GetStreamAsync(string url)
```

### `JsonExtensions`

Resolves JSON Pointers and builds metadata modifiers for selected non-public members.

[Source](../src/Extensions/JsonExtensions.cs) · Class

```csharp
static bool TryGetByPointer(this JsonElement root, string? pointer, out JsonElement value)
static Action<JsonTypeInfo> AddPrivateProperties<TAttribute>() where TAttribute : Attribute
static Action<JsonTypeInfo> AddPrivateProperties(Type declaredType)
static Action<JsonTypeInfo> AddPrivateProperty(Type declaredType, string propertyName)
```

### `LinqExtensions`

Provides extension methods for LINQ operations, allowing you to perform common query operations in a more concise and readable way.

[Source](../src/Extensions/LinqExtensions.cs) · Class

```csharp
static IEnumerable<T> Yield<T>(this T item)
static IEnumerable<T> YieldIf<T>(this T item, Func<T, bool> predicate)
static bool StartsWith<T>(this IEnumerable<T> first, IEnumerable<T> second)
static IEnumerable<T> LongSkip<T>(this IEnumerable<T> source, long count)
static IEnumerable<T> LongTake<T>(this IEnumerable<T> source, long count)
static IEnumerable<T> LongSkipIterator<T>(this IEnumerable<T> source, long count)
static IEnumerable<T> LongTakeIterator<T>(this IEnumerable<T> source, long count)
static IEnumerable<long> RangeLong(this long start, long count)
```

### `ListExtensions`

Provides extension methods for lists.

[Source](../src/Extensions/ListExtensions.cs) · Class

```csharp
static void Shuffle<T>(this IList<T> list, Random? rng = null)
static List<T> Clone<T>(this IEnumerable<T> source)
static void Move<T>(this List<T> list, int oldIndex, int newIndex)
static void Move<T>(this List<T> list, T item, int newIndex)
static void MoveUp<T>(this List<T> list, T item)
static void MoveDown<T>(this List<T> list, T item)
static int IndexOf<T>(this IReadOnlyList<T> list, T item, IEqualityComparer<T>? comparer = null)
static int FindIndex<T>(this IReadOnlyList<T> list, Predicate<T> predicate)
```

### `MathExtensions`

Provides extension methods for mathematical operations, including clamping, modulus calculation, and random number generation.

[Source](../src/Extensions/MathExtensions.cs) · Class

```csharp
static T Clamp<T>(this T value, T min, T max) where T : IComparable<T>
static T Mod<T>(this T n, T m) where T : IComparable<T>
static decimal NextDecimal(this Random rand, decimal minimum, decimal maximum)
static int RoundToInt(this decimal value, int decimals = 2, MidpointRounding mode = AwayFromZero)
static long NextLong(this Random rand, long minimum, long maximum)
static ulong NextULong(this Random rand, ulong minimum, ulong maximum)
```

### `NativeExtensions`

Provides extension methods for native (unmanaged) interoperability operations, including pointer reads, UTF-8 string conversion, and length calculation.

[Source](../src/Extensions/NativeExtensions.cs) · Class

```csharp
static string ToUtf8String(this nint ptr)
static nint ToUnmanagedUtf8String(this string? value)
static int ReadInt32(this nint ptr)
static long ReadInt64(this nint ptr)
static bool ReadBoolean(this nint ptr)
static int GetStringLength(this nint ptr)
```

### `ObjectExtensions`

Provides extension methods for objects, including JSON-based cloning, property copying, fluent configuration, and casting.

[Source](../src/Extensions/ObjectExtensions.cs) · Class

```csharp
static T? CloneJson<T>(this T source, JsonSerializerOptions? settings = null)
static void ClonePropertiesTo(this object source, object destination, params string[] ignored)
static void ClonePropertiesFrom(this object destination, object source, params string[] ignored)
static T With<T>(this T obj, Action<T>? setter)
static T Cast<T>(this object? value)
static T? CastAs<T>(this object? value) where T : class
```

### `ParseRef<T>`

Reads a value from `input` and consumes the matching text.

[Source](../src/Extensions/ErrorPolicyExtensions.cs) · Delegate

```csharp
public delegate T ParseRef<out T>(ref string input);
```

### `PathExtensions`

Provides extension methods for path and file name string manipulation.

[Source](../src/Extensions/PathExtensions.cs) · Class

```csharp
static string SanitizePath(this string? path, char? replacement = null)
static string MakeValidFileName(this string? path, bool underscore = true)
static string SanitizeFileName(this string? fileName, bool underscore = true)
static bool IsSubPathOf(this string? path, string? baseDirPath)
static string ToStandardPath(this string? path)
```

### `ReflectionExtensions`

Provides comprehensive reflection helpers for type inspection, dynamic invocation, private member access, expression tree analysis, and metadata extraction.

[Source](../src/Extensions/ReflectionExtensions.cs) · Class

`IsNullableValueType()` only recognizes `Nullable<T>` (e.g. `int?`). `CanBeNull()` also accepts reference types. Runtime `Type` does not distinguish `string` and `string?`.

```csharp
static string GetPropertyName<TBlock, TProp>(this Expression<Func<TBlock, TProp>> selector)
static bool IsPropertyAccess(this Expression? expression)
static PropertyInfo? GetPropertyInfoFromExpression(this Expression? expression)
static Type ExtractCollectionType<TSource, TProperty>(this Expression<Func<TSource, TProperty?>> propertySelector)
static Type ExtractCollectionType<TSource, TProperty>(this Func<TSource, TProperty?> getter)
static Func<TBlock, object?>? CreatePropertyGetter<TBlock>(this string propertyName, string parameterName = "block")
static Expression<Func<TBlock, TProp>> GetPropertyAccessor<TBlock, TProp>(this string propertyName, string parameterName = "b")
static Action<TBlock, TProp>? CreatePropertySetter<TBlock, TProp>(this string propertyName, string blockParamName = "b", string valueParamName = "value")
static bool PropertyExists<TBlock>(string propertyName)
static T GetPrivatePropertyValue<T>(this object obj, string propName)
static void SetPrivatePropertyValue<T>(this object obj, string propName, T val)
static T GetPublicProperty<T>(this object obj, string propName)
static void SetPublicProperty<T>(this object obj, string propName, T val)
static bool HasPublicProperty(this object? obj, string propName)
static bool TryGetPropertyValue<T>(this object? obj, string? propName, out T value)
static PropertyInfo? GetPropertyDeep(this Type? type, string propName, BindingFlags flags)
static T GetPrivateFieldValue<T>(this object obj, string fieldName, BindingFlags bindingFlags = Default)
static FieldInfo GetPrivateStaticField(this object obj, string fieldName)
static void SetPrivateFieldValue<T>(this object obj, string fieldName, T val, BindingFlags bindingAttr = Default)
static TResult InvokePrivateMethod<TResult>(this object obj, string methodName, params object?[] parameters)
static bool HasStaticMethod(this Type type, string methodName)
static object? InvokeGenericMethod(this object target, string methodName, Type genericType)
static object? InvokeGenericMethod(this object target, string methodName, BindingFlags bindingAttr, Type genericType, params object?[] parameters)
static T Construct<T>(this Type[] paramTypes, object?[] paramValues)
static object? CreateInstanceByTypeName(this string typeName, params object?[] parameters)
static string? FindConstantName<T>(Type containingType, T value)
static TAttribute? GetAttribute<TAttribute>(this Enum value) where TAttribute : Attribute
static object[] GetAttributes(this Enum value)
static void AddEventHandler(this EventInfo info, object target, MethodInfo method)
static bool IsNumeric(this Type type)
static bool IsNullableValueType(this Type type)
static Type GetUnderlyingType(this Type type)
static bool CanBeNull(this Type type)
static bool IsValueTypeNonPrimitive(this Type type)
static bool IsGenericListOfStructs(this Type type)
static bool SocketIsDisposed(this Socket s)
static bool IsDisposed(this CancellationTokenSource? tokenSource)
static void CopyPropertiesTo(this object? source, object? target)
static void ResetProperties<T>(this T currentInstance) where T : class, new()
```

### `StreamExtensions`

Extension methods for `System.IO.Stream`.

[Source](../src/Extensions/StreamExtensions.cs) · Class

```csharp
static byte[] ReadToEnd(this Stream stream)
static byte[] ReadAllBytes(this Stream stream)
static byte[] ReadAllBytes(this Stream stream, int maxBytes)
static Task<byte[]> ReadAllBytesAsync(this Stream stream, int maxBytes, CancellationToken cancellationToken = default)
static Task<string> ComputeSha256HexAsync(this Stream stream, CancellationToken cancellationToken = default)
static string ConvertToBase64(this Stream stream)
static byte[]? ReadLineAsBytes(this Stream stream)
static MemoryStream ToMemoryStream(this string str, Encoding? encoding = null)
static string? ReadLineAsString(this Stream stream, Encoding encoding)
```

### `StringBuilderExtensions`

Extension methods for `System.Text.StringBuilder`.

[Source](../src/Extensions/StringBuilderExtensions.cs) · Class

```csharp
static void AppendUrlEncoded(this StringBuilder sb, string? valueToEncode, int chunkSize = 2080)
```

### `StringExtensions`

Extension methods for strings.

[Source](../src/Extensions/StringExtensions.cs) · Class

```csharp
static string? TransformString(this string? input, StringTransformation transformation)
static string? TransformString(this string? input, params StringTransformation[] transformations)
static string ToAsciiDigits(this string text)
static string ToPersianDigits(this string text)
static string Unescape(this string str, bool useEnvNewLine = false)
static bool IsSubPathOf(string path, string baseDirPath)
static string WithEnding(this string str, string ending)
static string Right(this string value, int length)
static string RandomString(int size, bool lowerCase = false)
static string RandomGuid(int maxValue = 2, bool lowerCase = false)
static string Compress(this string uncompressedString)
static string Compress(this byte[] uncompressed)
static string Decompress(this string compressedString)
static string Decompress(this string compressedString, int maxBytes)
static string Quote(this string text)
static string SurroundWith(this string text, string surrounds)
static string GetUntilOrEmpty(this string text, string stopAt)
static string PadLeftToNearestMultiple(this string str, int factor, char paddingCharacter = '0')
static IEnumerable<string> SplitInChunks(this string str, int chunkSize, bool lastChunkCanBeShorter = true)
static string TruncatePretty(this string input, int maxLength, bool removeNewLines = false, bool includeLength = false)
static int CountOccurrences(this string input, string text)
static int CountLines(this string input)
static IEnumerable<char> CharsToTitleCase(this string input)
static string ToTitleCase(this string input)
static byte[] FromBase64(this string str, bool addPadding = true)
static string TrySplit(this string str, string separator, int index, StringSplitOptions options = RemoveEmptyEntries, string? defaultValue = null)
static string TryLastSplit(this string str, string separator, StringSplitOptions options = RemoveEmptyEntries, string? defaultValue = null)
static bool IsJson(this string? str)
static string RemoveInvalidChars(this string str)
static bool IsUrl(this string str)
static Dictionary<string, string> ToDictionary(this string str, string[] splitChar, StringSplitOptions options = None)
static Dictionary<string, object> ToDictionaryObject(this string str, string[] splitChar, StringSplitOptions options = None)
static Dictionary<string, string> ToDictionary(this string str, string splitChar = ";")
static Dictionary<string, string> ToDictionary(this string str, string pattern, string splitChar, int splitCount = 2)
static MemoryStream Base64ToBytes(this string base64)
static string[] SubstringsOrEmpty(this string self, string left, string right, int startIndex = 0, StringComparison comparison = Ordinal, int limit = 0)
static string[]? Substrings(this string self, string left, string right, int startIndex = 0, StringComparison comparison = Ordinal, int limit = 0, string[]? fallback = null)
static string[] SubstringsEx(this string self, string left, string right, int startIndex = 0, StringComparison comparison = Ordinal, int limit = 0)
static string? Substring(this string self, string left, string right, int startIndex = 0, StringComparison comparison = Ordinal, string? fallback = null)
static string SubstringOrEmpty(this string self, string left, string right, int startIndex = 0, StringComparison comparison = Ordinal)
static string SubstringEx(this string self, string left, string right, int startIndex = 0, StringComparison comparison = Ordinal)
static string? SubstringLast(this string self, string right, string left, int startIndex = -1, StringComparison comparison = Ordinal, string? notFoundValue = null)
static string SubstringLastOrEmpty(this string self, string right, string left, int startIndex = -1, StringComparison comparison = Ordinal)
static string SubstringLastEx(this string self, string right, string left, int startIndex = -1, StringComparison comparison = Ordinal)
static bool ContainsInsensitive(this string self, string value)
static string RemoveQuotesIfAny(this string text)
static List<string> SplitStringWithCharNotInsideQuotes(this string input, char toSplitAt)
static bool ToBoolean(this string value, bool defaultValue = false)
static string ReplaceStringsWithMappings(this string str, List<KeyValuePair<string, string>> replacements)
static string ReplaceFirst(this string text, string search, string replacement, StringComparison comparisonType = InvariantCultureIgnoreCase)
static string ToSpacedTitleCase(this string input)
static byte[] FromHex(this string hex, bool addPadding = true)
static string[] GetTrimmedParts(this string input, char separator, int count)
static string ToBase64(this string plainText, bool urlEncoded = false)
static string EscapeLogBraces(this string input)
static string PeekWord(this string text)
static int SkipBlanks(this string text, int index)
static int SkipWhitespace(this string text, int pos)
static bool TryReadWord(this string text, ref int pos, out string word)
static string ReadQuoted(this string text, ref int pos, string keyword)
static string ElementAtOrEmpty(this string[]? parts, int index)
```

### `TaskExtensions`

Provides extension methods for `System.Threading.Tasks.Task` and `System.Threading.Tasks.Task`1` to enhance their functionality.

[Source](../src/Extensions/TaskExtensions.cs) · Class

```csharp
static Task<T> WithCancellation<T>(this Task<T> task, CancellationToken cancellationToken, Action action, bool useSynchronizationContext = true)
```

### `UriExtensions`

Provides extension methods for the `System.Uri` class, allowing for easier manipulation and analysis of URIs.

[Source](../src/Extensions/UriExtensions.cs) · Class

```csharp
static Uri TrimLastSegment(this Uri uri)
static bool EndsWith(this Uri uri, string value)
static Uri Append(this Uri uri, params string[] segments)
static Uri Append(this Uri uri, Uri value)
static Uri GetParentDirectory(this Uri uri)
```

## Interop

### `NativeMethods.Windows.EnumWindowProc`

Callback signature for `NativeMethods.Windows.EnumChildWindows(System.IntPtr,NativeMethods.Windows.EnumWindowProc,System.IntPtr)`.

[Source](../src/Interop/NativeMethods.cs) · Delegate

```csharp
public delegate bool EnumWindowProc(IntPtr hwnd, IntPtr lParam);
```

### `NativeMethods`

Declares P/Invoke bindings for Windows and Unix native libraries.

[Source](../src/Interop/NativeMethods.cs) · Class


### `NativeMethods.Windows.POINT`

Defines a Win32 POINT with X and Y coordinates in screen space.

[Source](../src/Interop/NativeMethods.cs) · Struct

```csharp
int X
int Y
```

### `NativeMethods.Windows.RECT`

Defines a Win32 RECT with edge coordinates in screen space.

[Source](../src/Interop/NativeMethods.cs) · Struct

```csharp
int Left
int Top
int Right
int Bottom
```

### `SafeLibdlHandle`

Wraps a Unix shared-object handle returned by dlopen.

[Source](../src/Interop/SafeLibdlHandle.cs) · Class

```csharp
override bool ReleaseHandle()
```

### `SafeWin32LibraryHandle`

Wraps a Windows module handle returned by LoadLibrary.

[Source](../src/Interop/SafeWin32LibraryHandle.cs) · Class

```csharp
override bool ReleaseHandle()
```

### `NativeMethods.Unix`

Declares P/Invoke bindings for Unix-like native libraries (glibc, libdl, macOS libSystem).

[Source](../src/Interop/NativeMethods.cs) · Class

```csharp
const int RTLD_LAZY
const int RTLD_NOW
static extern SafeLibdlHandle dlopen(string filename, int flags = 2)
static extern int dlclose(nint handle)
static extern nint dlerror()
static extern nint dlsym(SafeLibdlHandle handle, string name)
static string? GetLastError()
static extern int getpid()
static extern int chmod(string path, uint mode)
static extern int MallocTrim(nuint pad)
static extern void MallocZonePressureRelief(nint zone, nuint goal)
```

### `NativeMethods.Windows`

Declares Win32 P/Invoke bindings for Kernel32, User32, and Psapi.

[Source](../src/Interop/NativeMethods.cs) · Class

```csharp
static extern bool SetDllDirectory(string? lpPathName)
static extern SafeWin32LibraryHandle LoadLibrary(string libname)
static extern nint GetProcAddress(SafeWin32LibraryHandle hModule, string procName)
static extern bool FreeLibrary(nint hModule)
static extern uint GetLastError()
static extern nint VirtualAllocEx(nint hProcess, nint lpAddress, nuint dwSize, uint flAllocationType, uint flProtect)
static extern bool WriteProcessMemory(nint hProcess, nint lpBaseAddress, byte[] lpBuffer, nuint nSize, out nuint lpNumberOfBytesWritten)
static extern bool VirtualFreeEx(nint hProcess, nint lpAddress, nuint dwSize, uint dwFreeType)
static extern nint GetConsoleWindow()
static extern nint FindWindowEx(nint parentHandle, nint childAfter, string className, string? windowTitle)
static extern nint FindWindow(string? lpClassName, string? lpWindowName)
static extern bool SetWindowText(nint hwnd, string lpString)
static extern int GetWindowTextLength(nint hWnd)
static extern int GetWindowText(nint hWnd, StringBuilder lpString, int nMaxCount)
static extern bool ShowWindow(nint hWnd, int nCmdShow)
static extern uint GetWindowThreadProcessId(nint hWnd, out uint lpdwProcessId)
static extern nint SendMessage(nint hWnd, uint Msg, nint wParam, string? lParam)
static extern nint SendMessage(nint hWnd, int Msg, int wParam, StringBuilder lParam)
static extern nint SendMessage(nint hWnd, uint Msg, nint wParam, nint lParam)
static extern bool PostMessage(nint hWnd, uint Msg, nint wParam, nint lParam)
static extern bool EnumChildWindows(nint hwndParent, EnumWindowProc lpEnumFunc, nint lParam)
static extern int GetClassName(nint hWnd, StringBuilder lpClassName, int nMaxCount)
static extern bool SetForegroundWindow(nint hWnd)
static extern bool IsIconic(nint hWnd)
static extern bool GetWindowRect(nint hWnd, out RECT lpRect)
static extern nint GetForegroundWindow()
static extern bool ShowWindowAsync(nint hWnd, int nCmdShow)
static extern bool PrintWindow(nint hwnd, nint hDC, uint nFlags)
static extern bool GetCursorPos(out POINT lpPoint)
static extern bool EmptyWorkingSet(nint hProcess)
```

## Logging

### `DefaultLogger`

A global facade that routes all logging operations within the assembly through one `ILogger`.

[Source](../src/Logging/DefaultLogger.cs) · Class

```csharp
static ILogger Logger { get; }
static void SetLog(ILogger newLogger)
```

### `EventId`

Uniquely identifies a log event.

[Source](../src/Logging/EventId.cs) · Struct

```csharp
EventId(int id, string? name = null)
int Id { get; }
string? Name { get; }
override string ToString()
bool Equals(EventId other)
override bool Equals(object? obj)
override int GetHashCode()
static bool operator ==(EventId left, EventId right)
static bool operator !=(EventId left, EventId right)
```

### `ILogEntry`

Represents a single entry in the application log.

[Source](../src/Logging/ILogEntry.cs) · Interface

```csharp
string Message { get; set; }
Color Color { get; set; }
DateTime Time { get; }
LogLevel Level { get; set; }
string CategoryName { get; set; }
Dictionary<string, object> Additional { get; set; }
```

### `ILogger`

Defines methods for logging structured messages with different severity levels, event IDs, and scopes.

[Source](../src/Logging/ILogger.cs) · Interface

```csharp
string? Prefix { get; }
bool IsEnabled(LogLevel logLevel)
IDisposable BeginScope<TState>(TState state)
void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
void Log(ILogEntry logEntry)
void Log(LogLevel level, string message, Exception? innerException = null)
```

### `ILogger<TCategoryName>`

A generic logger interface whose category name is derived from the type name of `TCategoryName`.

[Source](../src/Logging/ILogger.cs) · Interface


### `LogEntry`

Represents a single log entry that implements `ILogEntry`.

[Source](../src/Logging/LogEntry.cs) · Class

```csharp
LogEntry()
LogEntry(LogLevel level, string message, string categoryName)
LogEntry(LogLevel level, string message, string categoryName, Dictionary<string, object>? additional)
LogEntry(LogLevel level, string message, string categoryName, Color color)
LogEntry(LogLevel level, string message, string categoryName, Color color, Dictionary<string, object>? additional)
string Message { get; set; }
Color Color { get; set; }
DateTime Time { get; set; }
LogLevel Level { get; set; }
string CategoryName { get; set; }
Dictionary<string, object> Additional { get; set; }
```

### `LogLevel`

How critical a log entry is.

[Source](../src/Logging/LogLevel.cs) · Enum

```csharp
Info = 0
Warning = 1
Error = 2
Critical = 3
Debug = 4
```

### `TraceLogger`

Writes log entries to `System.Diagnostics.Trace` as structured JSON.

[Source](../src/Logging/TraceLogger.cs) · Class

```csharp
TraceLogger()
TraceLogger(string? prefix)
TraceLogger(string? prefix, string categoryName)
string? Prefix { get; set; }
bool LogEnabled { get; set; }
LogLevel MinimumLevel { get; set; }
bool IsEnabled(LogLevel logLevel)
IDisposable BeginScope<TState>(TState state)
void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
void Log(ILogEntry logEntry)
void Log(LogLevel level, string message, Exception? innerException = null)
void LogDebug(ILogEntry logEntry)
void LogInfo(ILogEntry logEntry)
void LogWarning(ILogEntry logEntry)
void LogError(ILogEntry logEntry)
void LogCritical(ILogEntry logEntry)
```

## Networking

### `CookieUtils`

Provides functionality for normalizing and processing cookies according to the application's requirements.

[Source](../src/Networking/CookieUtils.cs) · Class

```csharp
static bool Enabled { get; set; }
static bool Trim { get; set; }
static bool Path { get; set; }
static bool CommaEndingValue { get; set; }
static string Normalize(string rawCookie)
static string? GetDomain(string input)
```

### `HostUtils`

A helper class for working with IP addresses and ports.

[Source](../src/Networking/HostUtils.cs) · Class

```csharp
static byte[] GetPortBytes(int port)
static Task<byte[]> GetIPAddressBytesAsync(string destinationHost, bool preferIpv4 = true)
static IPAddress ResolveHostToIPAddress(string host)
```

### `HttpUtils`

Provides utility methods for working with the HTTP protocol.

[Source](../src/Networking/HttpUtils.cs) · Class

```csharp
const string NewLine
static readonly RemoteCertificateValidationCallback AcceptAllCertificationsCallback
static readonly Dictionary<string, string> MimeTypes
static string UrlEncode(string? str, Encoding? encoding = null)
static string ToQueryString(IEnumerable<KeyValuePair<string, string>> parameters, bool valuesUnescaped = false, bool keysUnescaped = false)
static string DetermineMediaType(string extension)
static string ToPostQueryString(IEnumerable<KeyValuePair<string, string>> parameters, bool dontEscape, Encoding? encoding = null)
static string GenerateMultipartBoundary()
static string IEUserAgent()
static string OperaUserAgent()
static string ChromeUserAgent()
static string FirefoxUserAgent()
static string OperaMiniUserAgent()
static string RandomUserAgent()
```

### `MIMEWordParser`

Utility class for parsing and decoding MIME encoded word strings.

[Source](../src/Networking/Mime/MIMEWordParser.cs) · Class

```csharp
static string Decode(string encodedWords)
```

### `PortUtils`

A helper class for working with port validation.

[Source](../src/Networking/PortUtils.cs) · Class

```csharp
static bool ValidatePort(int port)
static bool IsTcpPortInUse(int port)
static int ParsePort(string port)
```

### `Rfc2231Parser`

Decodes RFC 2231 parameters that use continuation, encoding, or both.

[Source](../src/Networking/Mime/Rfc2231Parser.cs) · Class

```csharp
static List<KeyValuePair<string, string>> Decode(string toDecode)
```

### `Rfc2822DateTime`

Provides robust functionality for parsing RFC 2822 formatted date-time strings.

[Source](../src/Networking/Mime/Rfc2822DateTime.cs) · Class

```csharp
static string[]? CustomDateTimeFormats { get; set; }
static DateTime StringToDate(string input)
```

### `SocksProtocolConstants`

Contains constant values, command codes, and status bytes defined in the SOCKS4 and SOCKS5 protocol specifications.

[Source](../src/Networking/SocksProtocolConstants.cs) · Class

```csharp
const int DefaultPort
const byte Socks4Version
const byte Socks4CommandConnect
const byte Socks4CommandBind
const byte Socks4RequestGranted
const byte Socks4RequestRejected
const byte Socks4RequestRejectedNoIdentd
const byte Socks4RequestRejectedIdMismatch
const byte Socks5Version
const byte Socks5AuthMethodNoAuth
const byte Socks5AuthMethodGssApi
const byte Socks5AuthMethodUserPass
const byte Socks5AuthMethodNoAcceptable
const byte Socks5CommandConnect
const byte Socks5CommandBind
const byte Socks5CommandUdpAssociate
const byte Socks5AddressTypeIPv4
const byte Socks5AddressTypeDomain
const byte Socks5AddressTypeIPv6
const byte Socks5StatusSucceeded
const byte Socks5StatusGeneralFailure
const byte Socks5StatusConnectionNotAllowed
const byte Socks5StatusNetworkUnreachable
const byte Socks5StatusHostUnreachable
const byte Socks5StatusConnectionRefused
const byte Socks5StatusTtlExpired
const byte Socks5StatusCommandNotSupported
const byte Socks5StatusAddressTypeNotSupported
```

## Numerics

### `BitMath`

Provides mathematical utility methods for bitwise operations.

[Source](../src/Numerics/BitMath.cs) · Class

```csharp
static int CountLeadingZeros(int value)
static bool IsPositivePowerOf2(int value)
static byte ReverseBits(byte value)
static byte ShiftLeft(byte value, int bits)
static byte ShiftRight(byte value, int bits)
static void Swap<T>(ref T left, ref T right)
```

### `BitOperations`

Provides static bit manipulation helpers for `System.UInt32` and `System.UInt64` values.

[Source](../src/Numerics/BitOperations.cs) · Class

```csharp
static int PopCount(uint value)
static int PopCount(ulong value)
static int TrailingZeroCount(uint value)
static int TrailingZeroCount(ulong value)
static int LeadingZeroCount(uint value)
static int LeadingZeroCount(ulong value)
static int Log2(uint value)
static int Log2(ulong value)
static bool IsPow2(uint value)
static bool IsPow2(ulong value)
static uint RoundUpToPowerOf2(uint value)
static ulong RoundUpToPowerOf2(ulong value)
static uint RotateLeft(uint value, int offset)
static ulong RotateLeft(ulong value, int offset)
static uint RotateRight(uint value, int offset)
static ulong RotateRight(ulong value, int offset)
```

### `BitPacking`

Provides methods for packing and unpacking data between byte arrays and integral types in both big-endian and little-endian formats.

[Source](../src/Numerics/BitPacking.cs) · Class

```csharp
static uint UInt32FromBEBytes(byte[] bytes, int offset)
static ulong UInt64FromBEBytes(byte[] bytes, int offset)
static uint UInt24FromLEBytes(byte[] bytes, int offset)
static uint UInt32FromLEBytes(byte[] bytes, int offset)
static void BEBytesFromUInt32(uint value, byte[] bytes, int offset)
static void BEBytesFromUInt64(ulong value, byte[] bytes, int offset)
static void LEBytesFromUInt24(uint value, byte[] bytes, int offset)
static void LEBytesFromUInt32(uint value, byte[] bytes, int offset)
```

### `Bitwise`

Provides utility methods for converting between byte arrays and their binary string (bit sequence) representations, as well as bitwise packing and unpacking of integers.

[Source](../src/Numerics/Bitwise.cs) · Class

```csharp
static byte[] ToByteArray(string str, bool addPadding = true)
static string ToBinaryString(byte[] bytes)
static long PackIntsToLong(int highPart, int lowPart)
static (int lowPart, int highPart) SplitLongToInts(long packedId)
```

### `FakeRNG`

A deterministic `System.Security.Cryptography.RandomNumberGenerator` that emits the UTF-8 bytes of a fixed salt instead of random data.

[Source](../src/Numerics/FakeRNG.cs) · Class

```csharp
FakeRNG(string salt)
override void GetBytes(byte[] data)
override void GetBytes(Span<byte> data)
```

### `Randomizer`

Provides a thread-local `System.Random` instance for each thread.

[Source](../src/Numerics/Randomizer.cs) · Class

```csharp
static Random Instance { get; }
```

## Runtime

### `DisposableBase`

Provides a base class for disposable objects, implementing the `System.IDisposable` interface.

[Source](../src/Runtime/DisposableBase.cs) · Class

```csharp
~DisposableBase()
event EventHandler<EventArgs>? Disposed
virtual bool IsDisposed { get; }
virtual void Dispose()
virtual void Dispose(bool disposing)
void AssertDisposed()
```

### `OpSysUtils`

Helper class for determining the operating system platform.

[Source](../src/Runtime/OpSysUtils.cs) · Class

```csharp
static OSPlatform GetCurrentOSPlatform()
static bool IsWindows()
static bool IsLinux()
static bool IsMacOS()
static Architecture GetOperatingSystemArchitecture()
static bool Is64Bit()
```

### `ProcessUtils`

Provides extension methods and utilities for `System.Diagnostics.Process`, allowing cross-platform execution of scripts, commands, and external applications.

[Source](../src/Runtime/ProcessUtils.cs) · Class

```csharp
static string? RunScript(string path)
static Task<string?> RunScriptAsync(string path)
static string ExecuteCommand(string fileName, string arguments = "")
static Task<string> ExecuteCommandAsync(string fileName, string arguments = "", CancellationToken cancellationToken = default(CancellationToken))
static void OpenHtmlInBrowser(string htmlContent, string? cacheFolderPath = null)
static Task OpenHtmlInBrowserAsync(string htmlContent, string? cacheFolderPath = null)
static void ShowInFileManager(string filePath)
static void OpenUrlOrFileInDefaultApp(string urlOrPath)
static bool WaitForMainWindowHandle(this Process process, TimeSpan timeout)
```

### `ReflectionCache`

Provides a high-performance, thread-safe cache for compiled expression delegates (property getters/setters) and PropertyInfo reflection metadata.

[Source](../src/Runtime/ReflectionCache.cs) · Class

```csharp
static int DelegateCacheSize { get; }
static int PropertyCacheSize { get; }
static int TotalCacheSize { get; }
static Func<TSource, TProperty> GetOrCreateGetter<TSource, TProperty>(string propertyName)
static Func<TSource, object?> GetOrCreateGetterBoxed<TSource>(string propertyName)
static Action<TSource, TProperty>? GetOrCreateSetter<TSource, TProperty>(string propertyName)
static Action<TSource, object?>? GetOrCreateSetterBoxed<TSource>(string propertyName)
static PropertyInfo GetPropertyInfo<TSource>(string propertyName)
static PropertyInfo GetPropertyInfo(Type sourceType, string propertyName)
static int PrewarmGetters<TSource>(IEnumerable<string> propertyNames)
static int PrewarmSetters<TSource>(IEnumerable<string> propertyNames)
static int PrewarmPropertyInfo<TSource>(IEnumerable<string> propertyNames)
static void Clear()
static int ClearType<TSource>()
static int ClearType(Type sourceType)
static string GetStatistics()
static Dictionary<string, int> GetCacheBreakdown()
```

### `ResourceUtils`

A utility class for reading embedded resources from assemblies.

[Source](../src/Runtime/ResourceUtils.cs) · Class

```csharp
static string ReadFile(string path, Assembly? customAssembly = null)
static Task<string> ReadFileAsync(string path, Assembly? customAssembly = null)
```

## Security

### `Apop`

Computes the Message Digest 5 (`System.Security.Cryptography.MD5`) hash for the APOP (Authentication Protocol) command in POP3 (Post Office Protocol version 3) to securely authenticate a user.

[Source](../src/Security/Authentication/Apop.cs) · Class

```csharp
static string ComputeDigest(string password, string serverTimestamp)
```

### `CramMd5`

Implements the CRAM-MD5 algorithm as specified in RFC 2195.

[Source](../src/Security/Authentication/CramMd5.cs) · Class

```csharp
static string ComputeDigest(string username, string password, string challenge)
```

### `HardwareFingerprint`

Provides a static method that returns a Base64-encoded SHA256 hash of hardware identifiers for Windows, Linux, and macOS, with a fallback based on machine properties.

[Source](../src/Security/HardwareFingerprint.cs) · Class

```csharp
static string GetHardwareId()
```

### `SecurityUtils`

Provides security-related utility methods for cryptographic operations.

[Source](../src/Security/SecurityUtils.cs) · Class

```csharp
static void Clear(Array array)
static byte[] GenerateRandomBytes(int count)
static byte[] Generate256BitsOfRandomEntropy()
```

## Serialization

### `AbstractConverter<TReal, TAbstract>`

Binds an abstract JSON contract to one concrete type, with the implementation listed first.

[Source](../src/Serialization/Json/Converters/AbstractConverter.cs) · Class

```csharp
public sealed class AbstractConverter<TReal, TAbstract>
    : InterfaceConverter<TAbstract, TReal> where TReal : TAbstract;
```

Use `options.Converters.Add(new AbstractConverter<Invoice, Document>());` when `Invoice` is the only implementation accepted for `Document`. The inherited read and write methods use `Invoice` without a discriminator. See the [round-trip test](../tests/Serialization/JsonTests.cs).


### `ConcreteTypeConverter<TConcrete>`

Creates bindings for all abstract contracts assignable from a single implementation.

[Source](../src/Serialization/Json/Converters/ConcreteTypeConverter.cs) · Class

```csharp
override bool CanConvert(Type typeToConvert)
override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
```

### `CustomDateTimeConverter`

Configures JSON parsing and formatting for DateTime and DateTimeOffset values.

[Source](../src/Serialization/Json/Converters/CustomDateTimeConverter.cs) · Class

```csharp
string DateTimeFormat { get; set; }
CultureInfo Culture { get; set; }
DateTimeStyles DateTimeStyles { get; set; }
override bool CanConvert(Type typeToConvert)
override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
```

### `InterfaceConverter<TInterface, TConcrete>`

Maps an interface or base contract to a single implementation without a discriminator.

[Source](../src/Serialization/Json/Converters/InterfaceConverter.cs) · Class

```csharp
InterfaceConverter()
override TInterface? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
override void Write(Utf8JsonWriter writer, TInterface value, JsonSerializerOptions options)
```

### `InterfaceConverterFactory<TInterface, TImplementation>`

Creates JSON converters for one explicitly selected contract, not its derived types.

[Source](../src/Serialization/Json/Converters/InterfaceConverterFactory.cs) · Class

```csharp
Type ImplementationType { get; }
Type InterfaceType { get; }
override bool CanConvert(Type typeToConvert)
override JsonConverter CreateConverter(Type typeToConvert, JsonSerializerOptions options)
```

### `JsonCreationConverter<T>`

Builds a result from a complete JSON value instead of individual reader tokens.

[Source](../src/Serialization/Json/Converters/JsonCreationConverter.cs) · Class

```csharp
abstract T Create(Type objectType, JsonElement element, JsonSerializerOptions options)
override sealed T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
```

### `JsonIncludePrivateAttribute`

Attribute to indicate that a private member (property or field) should be included during JSON serialization.

[Source](../src/Serialization/Json/JsonIncludePrivateAttribute.cs) · Class


### `KnownTypeConverter`

Register Apply as a resolver modifier; only declared KnownType(Type) contracts are accepted.

[Source](../src/Serialization/Json/Converters/KnownTypeConverter.cs) · Class

```csharp
static void Apply(JsonTypeInfo info)
```

### `LowercasePropertyNamesContractResolver`

Applies invariant lowercase naming to every character of a JSON property name.

[Source](../src/Serialization/Json/Resolvers/LowercasePropertyNamesContractResolver.cs) · Class

```csharp
override string ConvertName(string name)
```

### `PrivateContractResolver`

Adds non-public fields and properties marked with `JsonIncludePrivateAttribute` to JSON contracts.

[Source](../src/Serialization/Json/Resolvers/PrivateContractResolver.cs) · Class

```csharp
static PrivateContractResolver Instance { get; }
PrivateContractResolver()
```

### `SerializerUtils`

Provides reusable JSON presets, JSON round trips and file-based text and XML serialization.

[Source](../src/Serialization/Json/SerializerUtils.cs) · Class

```csharp
static JsonSerializerOptions GetJsonSerializerSettings(bool useConfigSettings = false)
static string SerializeObject(this object? value, JsonSerializerOptions? settings = null)
static T? DeserializeObject<T>(this string? value, JsonSerializerOptions? settings = null)
static T? Clone<T>(T type, JsonSerializerOptions? settings = null)
static string SerializeCamelCase<T>(this T obj)
static string SerializeLowerCase<T>(this T obj)
static Task WriteAllTextAsync(string path, string contents, CancellationToken cancellationToken = default(CancellationToken))
static Task WriteAllTextAsync(string contents, params string[] paths)
static void WriteToXmlFile<T>(string fileName, T objectToWrite, bool append = false) where T : new()
static T ReadFromXmlFile<T>(string fileName) where T : new()
```

## Text

### `Base64`

Utility class for dealing with Base64 encoded strings.

[Source](../src/Text/Encoding/Base64.cs) · Class

```csharp
static byte[] Decode(string base64Encoded, bool urlEncoded = false)
static string Decode(string base64Encoded, Encoding encoding, bool urlEncoded = false)
static string Encode(byte[] data, bool urlEncoded = false, Base64FormattingOptions options = None)
static bool IsValidBase64(this string base64Encoded)
```

### `StringBuilderPool.BuilderScope`

A stack-only `ref struct` that facilitates deterministic recycling of rented `System.Text.StringBuilder` instances via the C# using statement.

[Source](../src/Text/StringBuilderPool.cs) · Struct

```csharp
readonly StringBuilder Builder { get; }
readonly BuilderScope Append(string? value)
readonly BuilderScope AppendLine(string? value = null)
override readonly string ToString()
string ToStringAndDispose()
void Dispose()
```

### `EncodingCatalog`

[Source](../src/Text/Encoding/EncodingCatalog.cs) · Static class · [Examples](TEXT.md#encoding-choices)

```csharp
const string DefaultKey = "utf-8", DefaultGroupKey = "default", GroupAll = "all"
const string GroupUnicode = "unicode", GroupWestern = "western", GroupLegacyArabic = "legacy-arabic"
static event EventHandler? Changed
static IReadOnlyList<string> BuiltInKeys { get; }
static IReadOnlyList<string> AllKeys { get; }
static IReadOnlyList<string> GroupKeys { get; }
static bool IsCustom(string? key)
static bool Contains(string? key)
static bool TryGet(string? key, out Encoding encoding)
static Encoding Get(string? key)
static string GetDisplayName(string? key)
static string? FindKey(Encoding encoding)
static bool TryNormalizeKey(string? input, out string key)
static bool IsValidName(string? ianaOrCodePageName, out string? error)
static bool ContainsGroup(string? groupKey)
static IReadOnlyList<string> GetGroup(string? groupKey)
static IReadOnlyList<string> Filter(IEnumerable<string>? keys, out IReadOnlyList<string> unknownKeys)
static void Register(string key, string ianaOrCodePageName, string? displayName = null)
static void Register(string key, Encoding encoding, string? displayName = null)
static bool Unregister(string? key)
static void RegisterGroup(string groupKey, params string[] encodingKeys)
static bool UnregisterGroup(string? groupKey)
```

### `LocalizedText`

[Source](../src/Text/Localization/LocalizedText.cs) · Readonly struct · [Lookup and equality](TEXT.md#resource-lookup)

```csharp
static LocalizedText Empty { get; }
string KeyOrText { get; }
bool IsResourceKey { get; }
string Fallback { get; }
bool IsEmpty { get; }
static LocalizedText Raw(string? text)
static LocalizedText FromResource(string? resourceKey)
static LocalizedText FromResource(string? resourceKey, string? fallback)
static void RegisterResolver(Func<string, string, string?> resolver)
static void ResetResolver()
string Resolve()
string Resolve(Func<string, string, string?> resolver)
string TrySafeResolve()
string WithArgs(params object?[]? args)
string Format(IFormatProvider? provider, params object?[]? args)
override string ToString()
bool Equals(LocalizedText other)
bool Equals(string? other)
override bool Equals(object? obj)
override int GetHashCode()
static implicit operator LocalizedText(string? rawText)
static explicit operator string(LocalizedText localizedText)
static bool operator ==(LocalizedText left, LocalizedText right)
static bool operator !=(LocalizedText left, LocalizedText right)
static bool operator ==(LocalizedText left, string? right)
static bool operator !=(LocalizedText left, string? right)
static bool operator ==(string? left, LocalizedText right)
static bool operator !=(string? left, LocalizedText right)
```

### `LocalizedTextBinding`

[Source](../src/Text/Localization/LocalizedTextBinding.cs) · Sealed class · [WPF](TEXT.md#wpf-and-mvvm)

```csharp
LocalizedTextBinding(LocalizedText text, Func<string, string, string?>? resolver = null)
event PropertyChangedEventHandler? PropertyChanged
string Value { get; }
void Refresh()
```

### `StringTransformation`

[Source](../src/Text/StringTransformation.cs) · Enum · [Examples](TEXT.md#ordered-transformations)

```csharp
Default = 0, Lowercase = 1, Uppercase = 2, UrlEncode = 3, UrlDecode = 4,
Trim = 5, HtmlEncode = 6, HtmlDecode = 7, AsciiDigits = 8, PersianDigits = 9, NormalizeUnicode = 10
```

### `EncodingResolver`

Utility class used for mapping from a characterSet to an `System.Text.Encoding`.

[Source](../src/Text/Encoding/EncodingResolver.cs) · Class

```csharp
static FallbackDecoderDelegate? FallbackDecoder { set; }
static Encoding FindEncoding(string characterSet)
static bool TryFindEncoding(string? characterSet, out Encoding encoding)
static void AddMapping(string characterSet, Encoding encoding)
```

### `EncodingResolver.FallbackDecoderDelegate`

Resolves a character set that has no mapping and cannot be found by the general lookup.

[Source](../src/Text/Encoding/EncodingResolver.cs) · Delegate

```csharp
public delegate Encoding? FallbackDecoderDelegate(string characterSet);
```

### `QuotedPrintable`

Decodes Quoted-Printable text as defined in RFC 2045 and RFC 2047.

[Source](../src/Text/Encoding/QuotedPrintable.cs) · Class

```csharp
static string DecodeEncodedWord(string toDecode, Encoding encoding)
static byte[] DecodeContentTransferEncoding(string toDecode)
```

### `RegexPatternUtils`

Defines the regular expression patterns shared across the application.

[Source](../src/Text/RegexPatternUtils.cs) · Class

```csharp
const string OldTimezoneComponent
const string NewTimezoneComponent
const string TimeZoneAbbreviation
const string Year
const string Time
const string WeekdayComponent
const string MonthComponent
const string DayComponent
const string YearComponent
const string TimeComponent
const string ValidDate
const string InvalidDate
const string DashedDate
const string AnyDate
const string Whitespace
const string LeadingWhitespace
const string TrailingWhitespace
const string SpacesAroundColon
```

### `ScriptUtils`

Provides static helpers that analyze SilverBullet script text (SvbScript content).

[Source](../src/Text/ScriptUtils.cs) · Class

```csharp
static bool HasBlock(string? script, string? blockName, bool isBasicCheck = false, StringComparison comparisonType = OrdinalIgnoreCase)
static bool HasScript(string? script, string? codeType, bool isBasicCheck = false, StringComparison comparisonType = OrdinalIgnoreCase)
static string[] GetListOfVariables(string? script)
```

### `StringBuilderPool`

Provides a high-performance, thread-safe pool for `System.Text.StringBuilder` instances utilizing a `System.ThreadStaticAttribute` fast-path to eliminate lock contention and minimize garbage collection allocations.

[Source](../src/Text/StringBuilderPool.cs) · Class

```csharp
const int DefaultCapacity
const int MaxPooledCapacity
static StringBuilder Rent(int capacity = 256)
static void Return(StringBuilder? sb)
static string GetStringAndReturn(StringBuilder sb)
static string GetStringAndReturn(StringBuilder sb, int startIndex, int length)
static BuilderScope RentScope(int capacity = 256)
static BuilderScope RentScope(out StringBuilder builder, int capacity = 256)
static string BuildString(Action<StringBuilder> action, int capacity = 256)
static string BuildString<TState>(TState state, Action<StringBuilder, TState> action, int capacity = 256)
```

### `StringConstants`

Defines commonly used character sets for string generation and validation tasks.

[Source](../src/Text/StringConstants.cs) · Class

```csharp
const string Lowercase
const string Uppercase
const string Digits
const string Symbols
const string Hexadecimal
const string UpperCaseAndDigits
const string LowerCaseAndDigits
const string LettersOnly
const string Alphanumeric
const string AllCharacters
```
