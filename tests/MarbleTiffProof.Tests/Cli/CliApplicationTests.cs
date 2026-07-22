using System.Globalization;
using MarbleTiffProof.Cli;
using MarbleTiffProof.Core.Common;

namespace MarbleTiffProof.Tests.Cli;

public sealed class CliApplicationTests
{
    [Fact]
    public void Run_WithNoArguments_ShouldShowHelpAndSucceed()
    {
        var result = Run([]);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Contains("Usage:", result.Output);
        Assert.Contains("environment", result.Output);
        Assert.Contains("benchmark", result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    [InlineData("help")]
    public void Run_WithHelpArgument_ShouldShowHelpAndSucceed(
        string helpArgument)
    {
        var result = Run([helpArgument]);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Contains("Usage:", result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Fact]
    public void Run_WithUnknownCommand_ShouldReturnInvalidArguments()
    {
        var result = Run(["unknown-command"]);

        Assert.Equal(ExitCodes.InvalidArguments, result.ExitCode);
        Assert.Equal(string.Empty, result.Output);
        Assert.Contains("Unknown command:", result.Error);
        Assert.Contains("unknown-command", result.Error);
    }

    [Theory]
    [InlineData("inspect")]
    [InlineData("crop")]
    [InlineData("thumbnail")]
    [InlineData("normalize")]
    [InlineData("plan")]
    [InlineData("export")]
    [InlineData("verify")]
    [InlineData("benchmark")]
    public void Run_WithRegisteredCommand_ShouldReturnNotImplemented(
        string commandName)
    {
        var result = Run([commandName]);

        Assert.Equal(
            ExitCodes.CommandNotImplemented,
            result.ExitCode);

        Assert.Equal(string.Empty, result.Output);
        Assert.Contains(commandName, result.Error);
        Assert.Contains("not implemented", result.Error);
    }

    [Fact]
    public void Run_WithCommandHelp_ShouldShowCommandHelpAndSucceed()
    {
        var result = Run(["inspect", "--help"]);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Contains("Command: inspect", result.Output);
        Assert.Contains("Description:", result.Output);
        Assert.Contains("Registered but not implemented", result.Output);
        Assert.Equal(string.Empty, result.Error);
    }

    [Fact]
    public void Run_WithGenerateTestImageCommand_ShouldNotBeNotImplemented()
    {
        var result = Run(["generate-test-image", "--help"]);

        Assert.Equal(ExitCodes.Success, result.ExitCode);
        Assert.Contains("Command: generate-test-image", result.Output);
        Assert.Contains("Status: Implemented.", result.Output);
    }

    [Fact]
    public void CommandCatalog_ShouldContainExactlyTheExpectedCommands()
    {
        var commandNames = CliCommandCatalog.All
            .Select(command => command.Name)
            .ToArray();

        Assert.Equal(
            [
                "environment",
                "generate-test-image",
                "inspect",
                "crop",
                "thumbnail",
                "normalize",
                "plan",
                "export",
                "verify",
                "benchmark"
            ],
            commandNames);

        Assert.Equal(
            commandNames.Length,
            commandNames.Distinct(
                StringComparer.OrdinalIgnoreCase).Count());
    }

    private static CliRunResult Run(string[] args)
    {
        using var output =
            new StringWriter(CultureInfo.InvariantCulture);

        using var error =
            new StringWriter(CultureInfo.InvariantCulture);

        var exitCode = CliApplication.Run(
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
}
