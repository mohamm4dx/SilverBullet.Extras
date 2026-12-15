using System.Drawing;

namespace SilverBullet.Extras;

/// <summary>
/// A static class that provides extension methods for working with colors.
/// </summary>
public static class ColorExtensions
{
    #region Methods
    /// <summary>
    /// Calculates the average color (per-channel arithmetic mean) of an array of colors.
    /// </summary>
    /// <param name="colors">Array of colors. It must contain at least one color.</param>
    /// <returns>The average color.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="colors"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="colors"/> is empty.</exception>
    /// <remarks>The name is kept for compatibility. The result is the mean, not the statistical median.</remarks>
    public static Color MedianColor(Color[] colors)
    {
        ThrowHelper.ThrowIfNull(colors, nameof(colors));
        ThrowHelper.ThrowIfInvalidArgument(colors.Length == 0,
            "At least one color is required.", nameof(colors));

        long a = 0, r = 0, g = 0, b = 0;
        foreach (var color in colors)
        {
            a += color.A;
            r += color.R;
            g += color.G;
            b += color.B;
        }
        int length = colors.Length;
        return Color.FromArgb((int)(a / length), (int)(r / length), (int)(g / length), (int)(b / length));
    }

    /// <summary>
    /// Creates a grayscale color with the specified darkness level.
    /// </summary>
    /// <param name="darkness">Darkness level (0-255).</param>
    /// <returns>The grayscale color.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="darkness"/> is outside 0 to 255.</exception>
    public static Color GrayTone(int darkness)
    {
        ThrowHelper.ThrowIfOutOfRange(darkness, 0, 255,
            "Darkness should be between 0 and 255.", nameof(darkness));

        return Color.FromArgb(255 - darkness, 255 - darkness, 255 - darkness);
    }

    /// <summary>
    /// Applies the given opacity to the color and returns the resulting color.
    /// </summary>
    /// <param name="color">Base color.</param>
    /// <param name="opacity">Opacity level (0.0 to 1.0).</param>
    /// <returns>The color with modified opacity.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="opacity"/> is outside 0.0 to 1.0.</exception>
    public static Color WithAlpha(this Color color, double opacity)
    {
        ThrowHelper.ThrowIfOutOfRange(opacity, 0, 1,
            "Opacity should be between 0.0 and 1.0.", nameof(opacity));

        var op = (byte)(opacity * 255);
        return Color.FromArgb(op, color.R, color.G, color.B);
    }

    /// <summary>
    /// Inverts the RGB values of the color.
    /// </summary>
    /// <param name="color">Base color.</param>
    /// <returns>The inverted color.</returns>
    public static Color Invert(this Color color)
    {
        return Color.FromArgb(color.A, 255 - color.R, 255 - color.G, 255 - color.B);
    }

    /// <summary>
    /// Adjusts the brightness of the color.
    /// </summary>
    /// <param name="color">Base color.</param>
    /// <param name="factor">Adjustment factor. Less than 1 darkens the color, greater than 1 brightens it. It must not be negative.</param>
    /// <returns>The adjusted color.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="factor"/> is negative.</exception>
    public static Color AdjustBrightness(this Color color, double factor)
    {
        ThrowHelper.ThrowIfOutOfRange(factor < 0,
            "Factor must not be negative.", nameof(factor));

        byte Adjust(byte component)
        {
            return (byte)Math.Min(255, component * factor);
        }

        return Color.FromArgb(color.A, Adjust(color.R), Adjust(color.G), Adjust(color.B));
    }

    /// <summary>
    /// Blends two colors together.
    /// </summary>
    /// <param name="colorA">First color.</param>
    /// <param name="colorB">Second color.</param>
    /// <param name="amountA">Proportion of first color in the blend (0.0 to 1.0).</param>
    /// <returns>The blended color.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="amountA"/> is outside 0.0 to 1.0.</exception>
    public static Color Blend(Color colorA, Color colorB, double amountA)
    {
        ThrowHelper.ThrowIfOutOfRange(amountA, 0, 1,
            "Amount should be between 0.0 and 1.0.", nameof(amountA));

        double amountB = 1 - amountA;
        return Color.FromArgb(
            (byte)(colorA.A * amountA + colorB.A * amountB),
            (byte)(colorA.R * amountA + colorB.R * amountB),
            (byte)(colorA.G * amountA + colorB.G * amountB),
            (byte)(colorA.B * amountA + colorB.B * amountB)
        );
    }

    /// <summary>
    /// Calculates a gradient color between two colors based on a blending factor.
    /// </summary>
    /// <param name="startColor">Starting color of the gradient.</param>
    /// <param name="endColor">Ending color of the gradient.</param>
    /// <param name="blendFactor">Blending factor. 0.0 will return the startColor, 1.0 will return the endColor, and values in between will return a gradient color.</param>
    /// <returns>The gradient color.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="blendFactor"/> is outside 0.0 to 1.0.</exception>
    public static Color GradientColor(Color startColor, Color endColor, double blendFactor)
    {
        ThrowHelper.ThrowIfOutOfRange(blendFactor, 0, 1,
            "Blend factor should be between 0.0 and 1.0.", nameof(blendFactor));

        byte Interpolate(byte start, byte end)
        {
            return (byte)(start + blendFactor * (end - start));
        }

        return Color.FromArgb(
            Interpolate(startColor.A, endColor.A),
            Interpolate(startColor.R, endColor.R),
            Interpolate(startColor.G, endColor.G),
            Interpolate(startColor.B, endColor.B)
        );
    }

    /// <summary>
    /// Calculates a gradient color from an array of colors based on a blend factor.
    /// </summary>
    /// <param name="colors">Array of colors for the gradient. Must have at least two colors.</param>
    /// <param name="blendFactor">Blending factor. 0.0 will return the first color, 1.0 will return the last color.</param>
    /// <returns>The gradient color.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="colors"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="colors"/> has fewer than two colors.</exception>
    public static Color MultiGradientColor(this Color[] colors, double blendFactor)
    {
        ThrowHelper.ThrowIfNull(colors, nameof(colors));
        ThrowHelper.ThrowIfInvalidArgument(colors.Length < 2,
            "There should be at least two colors in the list.", nameof(colors));

        if (blendFactor <= 0) return colors[0];
        if (blendFactor >= 1) return colors[^1];

        var scaledFactor = blendFactor * (colors.Length - 1);
        var startIndex = (int)scaledFactor;
        var endIndex = startIndex + 1;
        var localBlend = scaledFactor - startIndex;

        return GradientColor(colors[startIndex], colors[endIndex], localBlend);
    }

    /// <summary>
    /// Computes a linear gradient between two colors based on a given ratio.
    /// </summary>
    /// <param name="colorA">The starting color.</param>
    /// <param name="colorB">The ending color.</param>
    /// <param name="ratio">The ratio between the two colors (0.0 means fully colorA, 1.0 means fully colorB).</param>
    /// <returns>The resultant color after applying the linear gradient.</returns>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="ratio"/> is outside 0.0 to 1.0.</exception>
    public static Color LinearGradient(Color colorA, Color colorB, double ratio)
    {
        ThrowHelper.ThrowIfOutOfRange(ratio, 0, 1, paramName: nameof(ratio));

        var a = (byte)((colorB.A - colorA.A) * ratio + colorA.A);
        var r = (byte)((colorB.R - colorA.R) * ratio + colorA.R);
        var g = (byte)((colorB.G - colorA.G) * ratio + colorA.G);
        var b = (byte)((colorB.B - colorA.B) * ratio + colorA.B);

        return Color.FromArgb(a, r, g, b);
    }

    /// <summary>
    /// Computes a linear gradient based on the provided colors and their respective weights.
    /// </summary>
    /// <param name="colorsAndWeights">A list of color and weight pairs. The weight determines the influence of the color in the final mix. Weights must not be negative.</param>
    /// <returns>The resultant color after applying the linear gradient across all provided colors.</returns>
    /// <exception cref="ArgumentNullException"><paramref name="colorsAndWeights"/> is null.</exception>
    /// <exception cref="ArgumentException"><paramref name="colorsAndWeights"/> is empty, contains a negative weight, or its weights sum to zero.</exception>
    public static Color LinearGradient(IReadOnlyList<(Color color, double weight)> colorsAndWeights)
    {
        ThrowHelper.ThrowIfNull(colorsAndWeights, nameof(colorsAndWeights));
        ThrowHelper.ThrowIfInvalidArgument(colorsAndWeights.Count == 0,
            "At least one color is required.", nameof(colorsAndWeights));
        ThrowHelper.ThrowIfInvalidArgument(colorsAndWeights.Any(cw => cw.weight < 0),
            "Weights must not be negative.", nameof(colorsAndWeights));

        var totalWeight = colorsAndWeights.Sum(cw => cw.weight);
        ThrowHelper.ThrowIfInvalidArgument(totalWeight <= 0,
            "Total weights must be greater than zero.", nameof(colorsAndWeights));

        double a = 0, r = 0, g = 0, b = 0;

        foreach (var (color, weight) in colorsAndWeights)
        {
            a += color.A * weight;
            r += color.R * weight;
            g += color.G * weight;
            b += color.B * weight;
        }

        return Color.FromArgb(
            (byte)(a / totalWeight),
            (byte)(r / totalWeight),
            (byte)(g / totalWeight),
            (byte)(b / totalWeight));
    }
    #endregion
}
