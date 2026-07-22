namespace MarbleTiffProof.Core.Imaging;

public sealed record CoordinateTestImageRequest
{
    private static readonly int[] AllowedTileSizes = [128, 256, 512, 1024, 2048, 4096];

    public required int Width { get; init; }

    public required int Height { get; init; }

    public int TileSize { get; init; } = 512;

    public required string OutputPath { get; init; }

    public bool Overwrite { get; init; }

    public void Validate()
    {
        if (Width <= 0)
            throw new ArgumentException("Width must be positive.", nameof(Width));

        if (Height <= 0)
            throw new ArgumentException("Height must be positive.", nameof(Height));

        if (string.IsNullOrWhiteSpace(OutputPath))
            throw new ArgumentException("Output path must not be empty.", nameof(OutputPath));

        if (!AllowedTileSizes.Contains(TileSize))
            throw new ArgumentException(
                $"Tile size must be one of: {string.Join(", ", AllowedTileSizes)}.",
                nameof(TileSize));
    }
}
