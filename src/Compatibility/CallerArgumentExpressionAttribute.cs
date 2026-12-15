#if NETSTANDARD2_1
namespace System.Runtime.CompilerServices;

// The compiler recognizes this attribute by name, even on older reference assemblies.
[AttributeUsage(AttributeTargets.Parameter, Inherited = false)]
internal sealed class CallerArgumentExpressionAttribute(string parameterName) : Attribute
{
    #region Properties
    public string ParameterName { get; } = parameterName;
    #endregion
}
#endif
