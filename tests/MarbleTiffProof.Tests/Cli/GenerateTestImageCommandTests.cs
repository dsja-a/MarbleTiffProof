using System.Globalization;
using MarbleTiffProof.Cli;
using MarbleTiffProof.Cli.Commands;
using MarbleTiffProof.Core.Common;
using NetVips;

namespace MarbleTiffProof.Tests.Cli;

public sealed class GenerateTestImageCommandTests
{
    private const int DefaultWidth = 2560;
    private const int DefaultHeight = 1600;

    [Fact]
    public void Run_WithRequiredOptions_ShouldCreateTiff()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "2560",
            "--height", "1600",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.True(File.Exists(outputPath));
        Assert.Contains("Coordinate test image generated", result.Output);
        Assert.Contains("Regular TIFF header: True", result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Fact]
    public void Run_WithTileSize_ShouldUseSpecifiedTileSize()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "2048",
            "--height", "2048",
            "--output", outputPath,
            "--tile-size", "256"
        ]);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.True(File.Exists(outputPath));
        Assert.Contains("Tile size: 256", result.Output);
    }

    [Fact]
    public void Run_WithOverwriteFlag_ShouldReplaceExistingFile()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        File.WriteAllText(outputPath, "old-content");

        var result = RunCommand([
            "--width", "2560",
            "--height", "1600",
            "--output", outputPath,
            "--overwrite"
        ]);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.True(File.Exists(outputPath));
        Assert.False(File.Exists(outputPath + ".part"));

        using var saved = Image.NewFromFile(outputPath, memory: true);

        Assert.Equal(2560, saved.Width);
    }

    [Fact]
    public void Run_WithoutOverwriteWhenFileExists_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        File.WriteAllText(outputPath, "existing-content");

        var result = RunCommand([
            "--width", "2560",
            "--height", "1600",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.OutputWriteFailed, result.ExitCode);
        Assert.Equal("existing-content", File.ReadAllText(outputPath));
        Assert.Contains("already exists", result.Error);
    }

    [Fact]
    public void Run_MissingWidth_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--height", "1600",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("--width", result.Error);
    }

    [Fact]
    public void Run_MissingHeight_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "2560",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("--height", result.Error);
    }

    [Fact]
    public void Run_MissingOutput_ShouldFail()
    {
        var result = RunCommand([
            "--width", "2560",
            "--height", "1600"
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("--output", result.Error);
    }

    [Fact]
    public void Run_InvalidWidth_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "0",
            "--height", "1600",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
    }

    [Fact]
    public void Run_NegativeWidth_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "-1",
            "--height", "1600",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
    }

    [Fact]
    public void Run_InvalidTileSize_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "2560",
            "--height", "1600",
            "--output", outputPath,
            "--tile-size", "100"
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("Tile size", result.Error);
    }

    [Fact]
    public void Run_MissingWidthValue_ShouldFail()
    {
        var result = RunCommand([
            "--width"
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("--width", result.Error);
    }

    [Fact]
    public void Run_UnknownOption_ShouldFail()
    {
        var result = RunCommand([
            "--unknown"
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("Unknown option", result.Error);
    }

    [Fact]
    public void Run_WidthBelowMinimum_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "255",
            "--height", "1600",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("Width", result.Error);
    }

    [Fact]
    public void Run_WidthAboveMaximum_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "100001",
            "--height", "1600",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("Width", result.Error);
    }

    [Fact]
    public void Run_HeightBelowMinimum_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "2560",
            "--height", "255",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("Height", result.Error);
    }

    [Fact]
    public void Run_TotalPixelCountExceedsLimit_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "50000",
            "--height", "50000",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("1000000000", result.Error);
    }

    [Fact]
    public void Run_InvalidExtension_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.png");

        var result = RunCommand([
            "--width", "2560",
            "--height", "1600",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains(".tif", result.Error);
    }

    [Fact]
    public void Run_TileSizeExceedsWidth_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "256",
            "--height", "256",
            "--output", outputPath,
            "--tile-size", "512"
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("Tile size", result.Error);
    }

    [Fact]
    public void Run_TileSizeExceedsHeight_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCommand([
            "--width", "1024",
            "--height", "256",
            "--output", outputPath,
            "--tile-size", "512"
        ]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Contains("Tile size", result.Error);
    }

    [Fact]
    public void Run_WhenPartExistsWithoutOverwrite_ShouldFail()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        File.WriteAllText(outputPath + ".part", "existing-part");

        var result = RunCommand([
            "--width", "2560",
            "--height", "1600",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.OutputWriteFailed, result.ExitCode);
        Assert.Contains("already exists", result.Error);
        Assert.False(File.Exists(outputPath));
    }

    [Fact]
    public void CliApplication_RunGenerateTestImage_ShouldExecuteCommand()
    {
        using var directory = new TemporaryDirectory();

        var outputPath = Path.Combine(directory.Path, "test.tif");

        var result = RunCli([
            "generate-test-image",
            "--width", "2560",
            "--height", "1600",
            "--output", outputPath
        ]);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.DoesNotContain("not implemented", result.Output);
        Assert.DoesNotContain("not implemented", result.Error);
        Assert.Contains("Coordinate test image generated", result.Output);
    }

    [Fact]
    public void CliApplication_GenerateTestImageHelp_ShouldShowImplementedUsage()
    {
        var result = RunCli([
            "generate-test-image",
            "--help"
        ]);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Contains("Command: generate-test-image", result.Output);
        Assert.Contains("Status: Implemented.", result.Output);
        Assert.Contains("--width", result.Output);
        Assert.Contains("--height", result.Output);
        Assert.Contains("--output", result.Output);
        Assert.Contains("--tile-size", result.Output);
        Assert.Contains("--overwrite", result.Output);
    }

    private static CliRunResult RunCommand(string[] args)
    {
        using var output = new StringWriter(CultureInfo.InvariantCulture);
        using var error = new StringWriter(CultureInfo.InvariantCulture);

        var exitCode = GenerateTestImageCommand.Run(args, output, error);

        return new CliRunResult(
            exitCode,
            output.ToString(),
            error.ToString());
    }

    private static CliRunResult RunCli(string[] args)
    {
        using var output = new StringWriter(CultureInfo.InvariantCulture);
        using var error = new StringWriter(CultureInfo.InvariantCulture);

        var exitCode = CliApplication.Run(args, output, error);

        return new CliRunResult(
            exitCode,
            output.ToString(),
            error.ToString());
    }

    private sealed record CliRunResult(
        int ExitCode,
        string Output,
        string Error);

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
