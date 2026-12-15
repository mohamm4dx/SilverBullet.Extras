namespace SilverBullet.Extras;

/// <summary>
/// Binds an abstract JSON contract to one concrete type, with the implementation listed first.
/// </summary>
/// <typeparam name="TReal">A non-abstract implementation distinct from the contract.</typeparam>
/// <typeparam name="TAbstract">The declared interface or base type.</typeparam>
/// <remarks>
/// Register this converter in the serializer options before first use. No type discriminator
/// is required. Reads construct <typeparamref name="TReal"/>; writes reject other implementations.
/// </remarks>
/// <example><code>options.Converters.Add(new AbstractConverter&lt;Invoice, IDocument&gt;());</code></example>
public sealed class AbstractConverter<TReal, TAbstract> : InterfaceConverter<TAbstract, TReal> where TReal : TAbstract;
