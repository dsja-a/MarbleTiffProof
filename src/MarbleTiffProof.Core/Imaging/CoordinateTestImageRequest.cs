namespace MarbleTiffProof.Core.Imaging;

public sealed record CoordinateTestImageRequest
{
    private const int MinimumDimension = 256;
    private const int MaximumDimension = 100_000;
    private const long MaximumPixelCount = 1_000_000_000;

    private static readonly int[] AllowedTileSizes = [128, 256, 512, 1024, 2048, 4096];

    public required int Width { get; init; }

    public required int Height { get; init; }

    public int TileSize { get; init; } = 512;

    public required string OutputPath { get; init; }

    public bool Overwrite { get; init; }

    public void Validate()
    {
        if (Width < MinimumDimension || Width > MaximumDimension)
            throw new ArgumentOutOfRangeException(
                nameof(Width), Width,
                "Width must be between 256 and 100000 pixels.");

        if (Height < MinimumDimension || Height > MaximumDimension)
            throw new ArgumentOutOfRangeException(
                nameof(Height), Height,
                "Height must be between 256 and 100000 pixels.");

        var totalPixels = (long)Width * Height;

        if (totalPixels > MaximumPixelCount)
            throw new ArgumentOutOfRangeException(
                null,
                "Total pixel count cannot exceed 1000000000.");

        if (string.IsNullOrWhiteSpace(OutputPath))
            throw new ArgumentException(
                "Output path must not be empty.", nameof(OutputPath));

        var extension = Path.GetExtension(OutputPath);

        if (!string.Equals(extension, ".tif", StringComparison.OrdinalIgnoreCase)
            && !string.Equals(extension, ".tiff", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException(
                "Output must use the .tif or .tiff extension.",
                nameof(OutputPath));

        if (!AllowedTileSizes.Contains(TileSize))
            throw new ArgumentException(
                $"Tile size must be one of: {string.Join(", ", AllowedTileSizes)}.",
                nameof(TileSize));

        if (TileSize > Width || TileSize > Height)
            throw new ArgumentOutOfRangeException(
                nameof(TileSize), TileSize,
                "Tile size cannot be larger than the image dimensions.");
    }
}
