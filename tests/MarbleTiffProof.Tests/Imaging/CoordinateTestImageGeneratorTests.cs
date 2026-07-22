using MarbleTiffProof.Core.Imaging;
using NetVips;

namespace MarbleTiffProof.Tests.Imaging;

public sealed class CoordinateTestImageGeneratorTests
{
    private const int DefaultWidth = 2560;
    private const int DefaultHeight = 1600;
    private const int DefaultTileSize = 512;

    [Fact]
    public void Generate_ValidRequest_ShouldCreateTiffFile()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = CoordinateTestImageGenerator.Generate(
            CreateRequest(outputPath));

        Assert.True(File.Exists(outputPath));
        Assert.False(File.Exists(outputPath + ".part"));
        Assert.Equal(outputPath, result.OutputPath);
    }

    [Fact]
    public void Generate_ValidRequest_ShouldMatchDimensions()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = CoordinateTestImageGenerator.Generate(
            CreateRequest(outputPath));

        Assert.Equal(DefaultWidth, result.Width);
        Assert.Equal(DefaultHeight, result.Height);
    }

    [Fact]
    public void Generate_ShouldReturnRegularTiffMetadata()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = CoordinateTestImageGenerator.Generate(
            CreateRequest(outputPath));

        Assert.Equal(3, result.Bands);
        Assert.Equal(Enums.BandFormat.Uchar, result.BandFormat);
        Assert.Equal(Enums.Interpretation.Srgb, result.Interpretation);
        Assert.True(result.IsRegularTiffHeader);
        Assert.True(result.FileSizeBytes > 0);
    }

    [Fact]
    public void Generate_PixelNotOnGrid_ShouldMatchCoordinateFormula()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = CoordinateTestImageGenerator.Generate(
            CreateRequest(outputPath));

        using var saved = Image.NewFromFile(outputPath, memory: true);

        AssertPixel(saved, 200, 300, 200, 300 % 256, (200 + 300) % 256);
        AssertPixel(saved, 333, 155, 333 % 256, 155, (333 + 155) % 256);
        AssertPixel(saved, 500, 700, 500 % 256, 700 % 256, (500 + 700) % 256);
    }

    [Fact]
    public void Generate_PixelOnMinorGrid_ShouldBeGray()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = CoordinateTestImageGenerator.Generate(
            CreateRequest(outputPath));

        using var saved = Image.NewFromFile(outputPath, memory: true);

        AssertPixel(saved, 256, 333, 64, 64, 64);
        AssertPixel(saved, 257, 333, 64, 64, 64);
        AssertPixel(saved, 258, 333, 2, 77, 79);
    }

    [Fact]
    public void Generate_PixelOnMajorGrid_ShouldBeWhite()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = CoordinateTestImageGenerator.Generate(
            CreateRequest(outputPath));

        using var saved = Image.NewFromFile(outputPath, memory: true);

        AssertPixel(saved, 1024, 333, 255, 255, 255);
        AssertPixel(saved, 1029, 333, 255, 255, 255);
        AssertPixel(saved, 1030, 333, 6, 77, 83);
    }

    [Fact]
    public void Generate_CornerMarkerPixels_ShouldMatchExpected()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = CoordinateTestImageGenerator.Generate(
            CreateRequest(outputPath));

        using var saved = Image.NewFromFile(outputPath, memory: true);

        AssertPixel(saved, 100, 100, 255, 0, 0);
        AssertPixel(saved, DefaultWidth - 100, 100, 0, 255, 0);
        AssertPixel(saved, 100, DefaultHeight - 100, 0, 0, 255);
        AssertPixel(saved, DefaultWidth - 100, DefaultHeight - 100, 255, 255, 0);
    }

    [Fact]
    public void Generate_OriginMarker_ShouldBeCorrect()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = CoordinateTestImageGenerator.Generate(
            CreateRequest(outputPath));

        using var saved = Image.NewFromFile(outputPath, memory: true);

        AssertPixel(saved, 16, 16, 255, 255, 255);
        AssertPixel(saved, 48, 48, 0, 0, 0);
        AssertPixel(saved, 100, 100, 255, 0, 0);
    }

    [Fact]
    public void Generate_WhenOutputExistsWithoutOverwrite_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        File.WriteAllText(outputPath, "existing-content");

        var request = CreateRequest(outputPath) with { Overwrite = false };

        var exception = Assert.Throws<IOException>(
            () => CoordinateTestImageGenerator.Generate(request));

        Assert.Contains("already exists", exception.Message);
        Assert.False(File.Exists(outputPath + ".part"));
        Assert.True(File.Exists(outputPath));
        Assert.Equal("existing-content", File.ReadAllText(outputPath));
    }

    [Fact]
    public void Generate_WhenPartExistsWithoutOverwrite_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        File.WriteAllText(outputPath + ".part", "existing-part");

        var request = CreateRequest(outputPath) with { Overwrite = false };

        var exception = Assert.Throws<IOException>(
            () => CoordinateTestImageGenerator.Generate(request));

        Assert.Contains("already exists", exception.Message);
        Assert.False(File.Exists(outputPath));
        Assert.Equal("existing-part", File.ReadAllText(outputPath + ".part"));
    }

    [Fact]
    public void Generate_WithOverwrite_ShouldReplaceExistingFile()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        File.WriteAllText(outputPath, "old-content");

        var request = CreateRequest(outputPath) with { Overwrite = true };

        var result = CoordinateTestImageGenerator.Generate(request);

        Assert.True(File.Exists(outputPath));
        Assert.False(File.Exists(outputPath + ".part"));
        Assert.Equal(DefaultWidth, result.Width);
        Assert.Equal(DefaultHeight, result.Height);
        Assert.Equal(3, result.Bands);
        Assert.Equal(Enums.BandFormat.Uchar, result.BandFormat);
        Assert.Equal(Enums.Interpretation.Srgb, result.Interpretation);
        Assert.True(result.IsRegularTiffHeader);
    }

    [Fact]
    public void Validate_WhenWidthBelowMinimum_ShouldFail()
    {
        var request = CreateRequest("out.tif") with { Width = 255 };

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => request.Validate());

        Assert.Contains("Width", exception.Message);
        Assert.Contains("256", exception.Message);
    }

    [Fact]
    public void Validate_WhenWidthAboveMaximum_ShouldFail()
    {
        var request = CreateRequest("out.tif") with { Width = 100_001 };

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => request.Validate());

        Assert.Contains("Width", exception.Message);
        Assert.Contains("100000", exception.Message);
    }

    [Fact]
    public void Validate_WhenHeightBelowMinimum_ShouldFail()
    {
        var request = CreateRequest("out.tif") with { Height = 255 };

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => request.Validate());

        Assert.Contains("Height", exception.Message);
        Assert.Contains("256", exception.Message);
    }

    [Fact]
    public void Validate_WhenHeightAboveMaximum_ShouldFail()
    {
        var request = CreateRequest("out.tif") with { Height = 100_001 };

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => request.Validate());

        Assert.Contains("Height", exception.Message);
        Assert.Contains("100000", exception.Message);
    }

    [Fact]
    public void Validate_WhenTotalPixelCountExceedsLimit_ShouldFail()
    {
        var request = CreateRequest("out.tif") with
        {
            Width = 50_000,
            Height = 50_000
        };

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => request.Validate());

        Assert.Contains("1000000000", exception.Message);
    }

    [Fact]
    public void Validate_WhenExtensionIsNotTiff_ShouldFail()
    {
        var request = CreateRequest("out.png");

        var exception = Assert.Throws<ArgumentException>(
            () => request.Validate());

        Assert.Contains(".tif", exception.Message);
    }

    [Fact]
    public void Validate_WhenTileSizeExceedsWidth_ShouldFail()
    {
        var request = CreateRequest("out.tif") with
        {
            Width = 256,
            Height = 256,
            TileSize = 512
        };

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => request.Validate());

        Assert.Contains("Tile size", exception.Message);
    }

    [Fact]
    public void Validate_WhenTileSizeExceedsHeight_ShouldFail()
    {
        var request = CreateRequest("out.tif") with
        {
            Width = 1024,
            Height = 256,
            TileSize = 512
        };

        var exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => request.Validate());

        Assert.Contains("Tile size", exception.Message);
    }

    private static CoordinateTestImageRequest CreateRequest(string outputPath)
    {
        return new CoordinateTestImageRequest
        {
            Width = DefaultWidth,
            Height = DefaultHeight,
            TileSize = DefaultTileSize,
            OutputPath = outputPath,
            Overwrite = false
        };
    }

    private static void AssertPixel(
        Image image, int x, int y,
        double expectedR, double expectedG, double expectedB)
    {
        var pixel = image.Getpoint(x, y);

        Assert.Equal(3, pixel.Length);

        Assert.True(
            Math.Abs(pixel[0] - expectedR) < 1,
            $"R at ({x},{y}): expected {expectedR}, got {pixel[0]}");

        Assert.True(
            Math.Abs(pixel[1] - expectedG) < 1,
            $"G at ({x},{y}): expected {expectedG}, got {pixel[1]}");

        Assert.True(
            Math.Abs(pixel[2] - expectedB) < 1,
            $"B at ({x},{y}): expected {expectedB}, got {pixel[2]}");
    }

    private sealed class TemporaryDirectory : IDisposable
    {
        public TemporaryDirectory()
        {
            Path = System.IO.Path.Combine(
                System.IO.Path.GetTempPath(),
                "MarbleTiffProof.Tests",
                Guid.NewGuid().ToString("N"));

            Directory.CreateDirectory(Path);
        }

        public string Path { get; }

        public void Dispose()
        {
            if (Directory.Exists(Path))
                Directory.Delete(Path, recursive: true);
        }
    }
}
