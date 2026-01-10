namespace PointCommerce.Core.Common.ValueObjects;

/// <summary>
/// Value object containing product dimensions and weight.
/// Used for cubic weight (desi) calculation.
/// </summary>
public sealed record Dimensions
{
    /// <summary>
    /// Width (cm)
    /// </summary>
    public decimal Width { get; init; }

    /// <summary>
    /// Height (cm)
    /// </summary>
    public decimal Height { get; init; }

    /// <summary>
    /// Depth/Length (cm)
    /// </summary>
    public decimal Depth { get; init; }

    /// <summary>
    /// Weight (kg)
    /// </summary>
    public decimal Weight { get; init; }

    /// <summary>
    /// Creates a Dimensions value object.
    /// </summary>
    /// <param name="width">Width (cm)</param>
    /// <param name="height">Height (cm)</param>
    /// <param name="depth">Depth (cm)</param>
    /// <param name="weight">Weight (kg)</param>
    /// <exception cref="ArgumentException">Thrown when dimensions or weight are negative</exception>
    public Dimensions(decimal width, decimal height, decimal depth, decimal weight)
    {
        if (width <= 0)
            throw new ArgumentException("Width must be greater than zero.", nameof(width));

        if (height <= 0)
            throw new ArgumentException("Height must be greater than zero.", nameof(height));

        if (depth <= 0)
            throw new ArgumentException("Depth must be greater than zero.", nameof(depth));

        if (weight <= 0)
            throw new ArgumentException("Weight must be greater than zero.", nameof(weight));

        Width = width;
        Height = height;
        Depth = depth;
        Weight = weight;
    }

    /// <summary>
    /// Calculates cubic weight (desi).
    /// Desi = (Width x Height x Depth) / 3000
    /// </summary>
    public decimal CalculateDesi()
    {
        return (Width * Height * Depth) / 3000m;
    }

    /// <summary>
    /// Calculates volumetric weight used for shipping pricing.
    /// Volumetric weight = max(Desi, Actual Weight)
    /// </summary>
    public decimal CalculateVolumetricWeight()
    {
        var desi = CalculateDesi();
        return Math.Max(desi, Weight);
    }

    public override string ToString() => $"{Width}x{Height}x{Depth} cm, {Weight} kg (Desi: {CalculateDesi():F2})";
}

