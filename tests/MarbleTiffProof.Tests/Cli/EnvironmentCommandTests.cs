using System.Globalization;
using System.Text.Json;
using MarbleTiffProof.Cli;
using MarbleTiffProof.Cli.Commands;
using MarbleTiffProof.Core.Common;

namespace MarbleTiffProof.Tests.Cli;

public sealed class EnvironmentCommandTests
{
    [Fact]
    public void Run_WithoutOptions_ShouldPrintEnvironmentReport()
    {
        var result = RunEnvironment([]);

        Assert.Equal(
            ExitCodes.Success,
            result.ExitCode);

        Assert.Contains(
            "MarbleTiffProof environment report",
            result.Output);

        Assert.Contains(
            ".NET version:",
            result.Output);

        Assert.Contains(
            "libvips: 8.18.4",
            result.Output);

        Assert.Contains(
            "Drives:",
            result.Output);

        Assert.Equal(
            string.Empty,
            result.Error);
    }

    [Fact]
    public void Run_WithReportOption_ShouldWriteValidJson()
    {
        using var directory =
            new TemporaryDirectory();

        var reportPath = Path.Combine(
            directory.Path,
            "environment.json");

        var result = RunEnvironment(
            ["--report", reportPath]);

        Assert.Equal(
            ExitCodes.Success,
            result.ExitCode);

        Assert.True(File.Exists(reportPath));
        Assert.False(
            File.Exists($"{reportPath}.part"));

        using var document =
            JsonDocument.Parse(
                File.ReadAllText(reportPath));

        Assert.Equal(
            "MarbleTiffProof",
            document.RootElement
                .GetProperty("projectName")
                .GetString());

        Assert.Equal(
            "8.18.4",
            document.RootElement
                .GetProperty("vips")
                .GetProperty("libVipsVersion")
                .GetString());

        Assert.Contains(
            "Report:",
            result.Output);

        Assert.Equal(
            string.Empty,
            result.Error);
    }

    [Fact]
    public void Run_WithReportAndOverwrite_ShouldReplaceExistingFile()
    {
        using var directory =
            new TemporaryDirectory();

        var reportPath = Path.Combine(
            directory.Path,
            "environment.json");

        File.WriteAllText(
            reportPath,
            "old-content");

        var result = RunEnvironment(
            [
                "--report",
                reportPath,
                "--overwrite"
            ]);

        Assert.Equal(
            ExitCodes.Success,
            result.ExitCode);

        Assert.True(File.Exists(reportPath));
        Assert.False(
            File.Exists($"{reportPath}.part"));

        var content =
            File.ReadAllText(reportPath);

        Assert.DoesNotContain(
            "old-content",
            content);

        using var document =
            JsonDocument.Parse(content);

        Assert.Equal(
            JsonValueKind.Object,
            document.RootElement.ValueKind);
    }

    [Fact]
    public void Run_WhenReportExistsWithoutOverwrite_ShouldFail()
    {
        using var directory =
            new TemporaryDirectory();

        var reportPath = Path.Combine(
            directory.Path,
            "environment.json");

        File.WriteAllText(
            reportPath,
            "original-content");

        var result = RunEnvironment(
            ["--report", reportPath]);

        Assert.Equal(
            ExitCodes.OutputWriteFailed,
            result.ExitCode);

        Assert.Equal(
            "original-content",
            File.ReadAllText(reportPath));

        Assert.False(
            File.Exists($"{reportPath}.part"));

        Assert.Contains(
            "already exists",
            result.Error);
    }

    [Fact]
    public void Run_WithMissingReportPath_ShouldReturnInvalidArguments()
    {
        var result = RunEnvironment(
            ["--report"]);

        Assert.Equal(
            ExitCodes.InvalidArguments,
            result.ExitCode);

        Assert.Contains(
            "requires a JSON file path",
            result.Error);
    }

    [Fact]
    public void Run_WithOverwriteWithoutReport_ShouldReturnInvalidArguments()
    {
        var result = RunEnvironment(
            ["--overwrite"]);

        Assert.Equal(
            ExitCodes.InvalidArguments,
            result.ExitCode);

        Assert.Contains(
            "requires --report",
            result.Error);
    }

    [Fact]
    public void Run_WithUnknownOption_ShouldReturnInvalidArguments()
    {
        var result = RunEnvironment(
            ["--unknown"]);

        Assert.Equal(
            ExitCodes.InvalidArguments,
            result.ExitCode);

        Assert.Contains(
            "Unknown environment option",
            result.Error);
    }

    [Fact]
    public void CliApplication_RunEnvironment_ShouldExecuteCommand()
    {
        var result = RunCli(
            ["environment"]);

        Assert.Equal(
            ExitCodes.Success,
            result.ExitCode);

        Assert.Contains(
            "MarbleTiffProof environment report",
            result.Output);

        Assert.DoesNotContain(
            "not implemented",
            result.Error);
    }

    [Fact]
    public void CliApplication_EnvironmentHelp_ShouldShowImplementedUsage()
    {
        var result = RunCli(
            ["environment", "--help"]);

        Assert.Equal(
            ExitCodes.Success,
            result.ExitCode);

        Assert.Contains(
            "Command: environment",
            result.Output);

        Assert.Contains(
            "Status: Implemented.",
            result.Output);

        Assert.Contains(
            "--report <path.json>",
            result.Output);

        Assert.Contains(
            "--overwrite",
            result.Output);

        Assert.Equal(
            string.Empty,
            result.Error);
    }

    private static CliRunResult RunEnvironment(
        string[] args)
    {
        using var output =
            new StringWriter(
                CultureInfo.InvariantCulture);

        using var error =
            new StringWriter(
                CultureInfo.InvariantCulture);

        var exitCode =
            EnvironmentCommand.Run(
                args,
                output,
                error);

        return new CliRunResult(
            exitCode,
            output.ToString(),
            error.ToString());
    }

    private static CliRunResult RunCli(
        string[] args)
    {
        using var output =
            new StringWriter(
                CultureInfo.InvariantCulture);

        using var error =
            new StringWriter(
                CultureInfo.InvariantCulture);

        var exitCode =
            CliApplication.Run(
                args,
                output,
                error);

        return new CliRunResult(
            exitCode,
            output.ToString(),
            error.ToString());
    }

    private sealed record CliRunResult(
        int ExitCode,
        string Output,
        string Error);

    private sealed class TemporaryDirectory :
        IDisposable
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
            {
                Directory.Delete(
                    Path,
                    recursive: true);
            }
        }
    }
}
