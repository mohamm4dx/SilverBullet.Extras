using System.Globalization;

namespace SilverBullet.Extras;

/// <summary>
/// Provides a base class for disposable objects, implementing the <see cref="IDisposable"/> interface.
/// </summary>
public abstract class DisposableBase : IDisposable
{
    #region Destructor
    /// <summary>
    /// Finalizer for the <see cref="DisposableBase"/> class.
    /// </summary>
    ~DisposableBase()
    {
        Dispose(false);
    }
    #endregion

    #region Events
    /// <summary>
    /// Occurs when the object is disposed.
    /// Subscribers can listen to this event to perform additional cleanup or release references to this object.
    /// </summary>
    public event EventHandler<EventArgs>? Disposed;
    #endregion

    #region Properties
    /// <summary>
    /// Gets a value indicating whether the object has been disposed of.
    /// </summary>
    /// <value><c>true</c> if the object has been disposed of; otherwise, <c>false</c>.</value>
    public virtual bool IsDisposed { get; protected set; }
    #endregion

    #region Methods
    /// <summary>
    /// Releases the managed and unmanaged resources held by this object and raises <see cref="Disposed"/>.
    /// </summary>
    public virtual void Dispose()
    {
        if (!IsDisposed)
        {
            try
            {
                Dispose(true);
            }
            finally
            {
                IsDisposed = true;
                GC.SuppressFinalize(this);

                // Notify any subscribers that this object has successfully been disposed.
                Disposed?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>
    /// Releases unmanaged and - optionally - managed resources.
    /// </summary>
    /// <param name="disposing">
    /// Set to <c>true</c> to release both managed and unmanaged resources.<br/>
    /// Set to <c>false</c> to release only unmanaged resources.
    /// </param>
    protected virtual void Dispose(bool disposing)
    {
    }

    /// <summary>
    /// Throws an <see cref="ObjectDisposedException"/> if the object has been disposed of.
    /// </summary>
    /// <exception cref="ObjectDisposedException">Thrown if the object is in a disposed state.</exception>
    /// <remarks>
    /// This method can be used by derived classes to assert that the object has not been disposed.
    /// </remarks>
    protected void AssertDisposed()
    {
        if (IsDisposed)
        {
            var typeName = GetType().FullName;
            throw new ObjectDisposedException(typeName,
                string.Format(CultureInfo.InvariantCulture,
                "Cannot access a disposed {0}.",
                typeName));
        }
    }
    #endregion
}
