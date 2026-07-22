using NetVips;

namespace MarbleTiffProof.Core.Imaging;

public sealed record CoordinateTestImageResult
{
    public required string OutputPath { get; init; }
    public required long FileSizeBytes { get; init; }
    public required int Width { get; init; }
    public required int Height { get; init; }
    public required int Bands { get; init; }
    public required Enums.BandFormat BandFormat { get; init; }
    public required Enums.Interpretation Interpretation { get; init; }
    public required int TileSize { get; init; }
    public required bool IsRegularTiffHeader { get; init; }
}
