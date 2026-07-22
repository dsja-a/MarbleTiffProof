using MarbleTiffProof.Cli.Commands;
using MarbleTiffProof.Core;
using MarbleTiffProof.Core.Common;

namespace MarbleTiffProof.Cli;

/// <summary>
/// 提供可测试的MarbleTiffProof命令行执行入口。
/// </summary>
public static class CliApplication
{
    /// <summary>
    /// 执行命令行请求。
    /// </summary>
    /// <param name="args">命令行参数。</param>
    /// <param name="output">标准输出。</param>
    /// <param name="error">标准错误输出。</param>
    /// <returns>稳定退出码。</returns>
    public static int Run(
        IReadOnlyList<string> args,
        TextWriter output,
        TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        if (args.Count == 0)
        {
            WriteGeneralHelp(output);
            return ExitCodes.Success;
        }

        var firstArgument = args[0];

        if (IsHelpArgument(firstArgument))
        {
            WriteGeneralHelp(output);
            return ExitCodes.Success;
        }

        if (string.IsNullOrWhiteSpace(firstArgument))
        {
            error.WriteLine("The command name cannot be empty.");
            error.WriteLine(
                $"Run '{ProjectIdentity.Name}.Cli --help' to view available commands.");

            return ExitCodes.InvalidArguments;
        }

        var command = CliCommandCatalog.Find(firstArgument);

        if (command is null)
        {
            error.WriteLine($"Unknown command: {firstArgument}");
            error.WriteLine(
                $"Run '{ProjectIdentity.Name}.Cli --help' to view available commands.");

            return ExitCodes.InvalidArguments;
        }

        if (args.Count >= 2 && IsHelpArgument(args[1]))
        {
            WriteCommandHelp(command, output);
            return ExitCodes.Success;
        }

        if (string.Equals(
                command.Name,
                "environment",
                StringComparison.Ordinal))
        {
            return EnvironmentCommand.Run(
                args.Skip(1).ToArray(),
                output,
                error);
        }

        if (string.Equals(
                command.Name,
                "generate-test-image",
                StringComparison.Ordinal))
        {
            return GenerateTestImageCommand.Run(
                args.Skip(1).ToArray(),
                output,
                error);
        }

        error.WriteLine(
            $"Command '{command.Name}' is registered but not implemented.");

        return ExitCodes.CommandNotImplemented;
    }

    private static bool IsHelpArgument(string argument)
    {
        return string.Equals(
                   argument,
                   "--help",
                   StringComparison.OrdinalIgnoreCase)
               || string.Equals(
                   argument,
                   "-h",
                   StringComparison.OrdinalIgnoreCase)
               || string.Equals(
                   argument,
                   "help",
                   StringComparison.OrdinalIgnoreCase);
    }

    private static void WriteGeneralHelp(TextWriter output)
    {
        output.WriteLine(
            $"{ProjectIdentity.Name} - large TIFF validation CLI");
        output.WriteLine();
        output.WriteLine("Usage:");
        output.WriteLine(
            $"  {ProjectIdentity.Name}.Cli <command> [options]");
        output.WriteLine(
            $"  {ProjectIdentity.Name}.Cli --help");
        output.WriteLine();
        output.WriteLine("Commands:");

        foreach (var command in CliCommandCatalog.All)
        {
            output.WriteLine(
                $"  {command.Name,-20} {command.Description}");
        }

        output.WriteLine();
        output.WriteLine("Global options:");
        output.WriteLine("  -h, --help           Show help information.");
    }

    private static void WriteCommandHelp(
        CliCommandDefinition command,
        TextWriter output)
    {
        output.WriteLine($"Command: {command.Name}");
        output.WriteLine($"Description: {command.Description}");

        if (string.Equals(
                command.Name,
                "environment",
                StringComparison.Ordinal))
        {
            output.WriteLine("Status: Implemented.");
            output.WriteLine("Usage:");
            output.WriteLine(
                $"  {ProjectIdentity.Name}.Cli environment");
            output.WriteLine(
                $"  {ProjectIdentity.Name}.Cli environment --report <path.json>");
            output.WriteLine(
                $"  {ProjectIdentity.Name}.Cli environment --report <path.json> --overwrite");
            output.WriteLine("Options:");
            output.WriteLine(
                "  --report <path.json>  Write a JSON environment report.");
            output.WriteLine(
                "  --overwrite           Replace an existing report file.");

            return;
        }

        if (string.Equals(
                command.Name,
                "generate-test-image",
                StringComparison.Ordinal))
        {
            output.WriteLine("Status: Implemented.");
            output.WriteLine("Usage:");
            output.WriteLine(
                $"  {ProjectIdentity.Name}.Cli generate-test-image");
            output.WriteLine(
                $"    --width <pixels>");
            output.WriteLine(
                $"    --height <pixels>");
            output.WriteLine(
                $"    --output <path.tif>");
            output.WriteLine(
                $"    [--tile-size <size>]");
            output.WriteLine(
                $"    [--overwrite]");
            output.WriteLine("Options:");
            output.WriteLine(
                "  --width <pixels>       Image width in pixels (required).");
            output.WriteLine(
                "  --height <pixels>      Image height in pixels (required).");
            output.WriteLine(
                "  --output <path.tif>    Output TIFF file path (required).");
            output.WriteLine(
                "  --tile-size <size>     Tile size (128/256/512/1024/2048/4096, default 512).");
            output.WriteLine(
                "  --overwrite            Replace an existing output file.");

            return;
        }

        output.WriteLine(
            "Status: Registered but not implemented.");
    }
}
