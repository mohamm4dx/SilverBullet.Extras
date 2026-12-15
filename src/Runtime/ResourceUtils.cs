using System.Reflection;

namespace SilverBullet.Extras;

/// <summary>
/// A utility class for reading embedded resources from assemblies.
/// </summary>
public static class ResourceUtils
{
    #region Methods
    /// <summary>
    /// Reads the contents of an embedded file as a string.
    /// </summary>
    /// <param name="path">The full path/namespace to the embedded file (e.g., "Project.Folder.File.txt").</param>
    /// <param name="customAssembly">
    /// An optional custom assembly to read from.
    /// If <see langword="null"/>, it defaults to the assembly that called this method.
    /// </param>
    /// <returns>The string contents of the embedded file.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null or white space.</exception>
    /// <exception cref="System.IO.FileNotFoundException">The resource was not found in the assembly.</exception>
    public static string ReadFile(string path, Assembly? customAssembly = null)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path, "The resource path cannot be null or white space.", nameof(path));

        // GetCallingAssembly resolves the project that called this method.
        var assembly = customAssembly ?? Assembly.GetCallingAssembly();

        using var stream = assembly.GetManifestResourceStream(path);
        ThrowHelper.ThrowIfFileNotFound(stream is null, $"Embedded resource with path '{path}' was not found in assembly '{assembly.GetName().Name}'!");

        using var reader = new StreamReader(stream!);
        return reader.ReadToEnd();
    }

    /// <summary>
    /// Asynchronously reads the contents of an embedded file as a string.
    /// </summary>
    /// <param name="path">The full path/namespace to the embedded file (e.g., "Project.Folder.File.txt").</param>
    /// <param name="customAssembly">
    /// An optional custom assembly to read from.
    /// If <see langword="null"/>, it defaults to the assembly that called this method.
    /// </param>
    /// <returns>A task that represents the asynchronous read operation. The task result contains the contents of the embedded file.</returns>
    /// <exception cref="ArgumentException"><paramref name="path"/> is null or white space. Thrown synchronously.</exception>
    /// <exception cref="System.IO.FileNotFoundException">The resource was not found. Thrown synchronously.</exception>
    public static Task<string> ReadFileAsync(string path, Assembly? customAssembly = null)
    {
        ThrowHelper.ThrowIfNullOrWhiteSpace(path, "The resource path cannot be null or white space.", nameof(path));

        // Resolved before any await: GetCallingAssembly must run on the caller's frame.
        var assembly = customAssembly ?? Assembly.GetCallingAssembly();

        // Opened synchronously so argument and not-found errors match ReadFile.
        var stream = assembly.GetManifestResourceStream(path);
        ThrowHelper.ThrowIfFileNotFound(stream is null, $"Embedded resource with path '{path}' was not found in assembly '{assembly.GetName().Name}'!");

        return ReadStreamAsync(stream!);
    }

    /// <summary>
    /// Reads all text from a stream and disposes it.
    /// </summary>
    /// <param name="stream">The stream to read. Disposed by the reader.</param>
    /// <returns>A task that returns the text of the stream.</returns>
    private static async Task<string> ReadStreamAsync(Stream stream)
    {
        using var reader = new StreamReader(stream);
        return await reader.ReadToEndAsync().ConfigureAwait(false);
    }
    #endregion
}
