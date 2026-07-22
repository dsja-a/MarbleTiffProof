using System.Globalization;
using MarbleTiffProof.Core.Common;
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

        var result = GenerateImage(outputPath);

        Assert.Equal(ExitCodes.Success, GetExitCode(result));
        Assert.True(File.Exists(outputPath));
        Assert.False(File.Exists(outputPath + ".part"));
    }

    [Fact]
    public void Generate_ValidRequest_ShouldMatchDimensions()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = GenerateImage(outputPath);

        Assert.Equal(DefaultWidth, result.Width);
        Assert.Equal(DefaultHeight, result.Height);
    }

    [Fact]
    public void Generate_ValidRequest_ShouldUseUcharFormat()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = GenerateImage(outputPath);

        using var saved = Image.NewFromFile(outputPath, memory: true);

        Assert.Equal(Enums.BandFormat.Uchar, saved.Format);
        Assert.Equal(3, saved.Bands);
    }

    [Fact]
    public void Generate_ValidRequest_ShouldUseSrgbInterpretation()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = GenerateImage(outputPath);

        using var saved = Image.NewFromFile(outputPath, memory: true);

        Assert.Equal(Enums.Interpretation.Srgb, saved.Interpretation);
    }

    [Fact]
    public void Generate_PixelNotOnGrid_ShouldMatchCoordinateFormula()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = GenerateImage(outputPath);

        using var saved = Image.NewFromFile(outputPath, memory: true);

        AssertPixel(saved, 100, 100, 100, 100, 200);
        AssertPixel(saved, 123, 45, 123, 45, 168);
        AssertPixel(saved, 500, 300, 500 % 256, 300 % 256, (500 + 300) % 256);
    }

    [Fact]
    public void Generate_PixelOnMinorGrid_ShouldBeGray()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = GenerateImage(outputPath);

        using var saved = Image.NewFromFile(outputPath, memory: true);

        AssertPixel(saved, 256, 100, 64, 64, 64);
        AssertPixel(saved, 100, 256, 64, 64, 64);
        AssertPixel(saved, 512, 512, 64, 64, 64);
    }

    [Fact]
    public void Generate_PixelOnMajorGrid_ShouldBeWhite()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = GenerateImage(outputPath);

        using var saved = Image.NewFromFile(outputPath, memory: true);

        AssertPixel(saved, 1024, 0, 255, 255, 255);
        AssertPixel(saved, 0, 1024, 255, 255, 255);
        AssertPixel(saved, 2048, 1024, 255, 255, 255);
    }

    [Fact]
    public void Generate_CornerMarkerPixels_ShouldMatchExpected()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = GenerateImage(outputPath);

        using var saved = Image.NewFromFile(outputPath, memory: true);

        AssertPixel(saved, 10, 10, 255, 0, 0);
        AssertPixel(saved, 14, 14, 255, 0, 0);

        AssertPixel(saved, DefaultWidth - 15, 10, 0, 255, 0);
        AssertPixel(saved, DefaultWidth - 11, 14, 0, 255, 0);

        AssertPixel(saved, 10, DefaultHeight - 15, 0, 0, 255);
        AssertPixel(saved, 14, DefaultHeight - 11, 0, 0, 255);

        AssertPixel(saved, DefaultWidth - 15, DefaultHeight - 15, 255, 255, 0);
        AssertPixel(saved, DefaultWidth - 11, DefaultHeight - 11, 255, 255, 0);
    }

    [Fact]
    public void Generate_OriginMarker_ShouldBeCorrect()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = GenerateImage(outputPath);

        using var saved = Image.NewFromFile(outputPath, memory: true);

        AssertPixel(saved, 0, 0, 0, 0, 0);
        AssertPixel(saved, 8, 8, 0, 0, 0);

        AssertPixel(saved, 3, 3, 255, 255, 255);
        AssertPixel(saved, 5, 5, 255, 255, 255);
    }

    [Fact]
    public void Generate_WhenOutputExistsWithoutOverwrite_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        File.WriteAllText(outputPath, "existing-content");

        var request = CreateRequest(outputPath) with { Overwrite = false };

        var exception = Assert.Throws<InvalidOperationException>(
            () => CoordinateTestImageGenerator.Generate(request));

        Assert.Contains("already exists", exception.Message);

        Assert.False(File.Exists(outputPath + ".part"));
        Assert.True(File.Exists(outputPath));
        Assert.Equal("existing-content", File.ReadAllText(outputPath));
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

        using var saved = Image.NewFromFile(outputPath, memory: true);

        Assert.Equal(DefaultWidth, saved.Width);
        Assert.Equal(DefaultHeight, saved.Height);
    }

    private static CoordinateTestImageResult GenerateImage(string outputPath)
    {
        var request = CreateRequest(outputPath);

        return CoordinateTestImageGenerator.Generate(request);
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

    private static int GetExitCode(CoordinateTestImageResult result)
    {
        return result.ValidationPassed ? 0 : 11;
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
