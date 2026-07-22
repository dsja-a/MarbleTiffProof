using MarbleTiffProof.Core.Common;
using MarbleTiffProof.Core.Diagnostics;

namespace MarbleTiffProof.Cli.Commands;

/// <summary>
/// 实现environment环境诊断命令。
/// </summary>
public static class EnvironmentCommand
{
    /// <summary>
    /// 执行environment命令。
    /// </summary>
    /// <param name="args">environment之后的参数。</param>
    /// <param name="output">标准输出。</param>
    /// <param name="error">标准错误。</param>
    /// <returns>稳定退出码。</returns>
    public static int Run(
        IReadOnlyList<string> args,
        TextWriter output,
        TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        if (!TryParseOptions(
                args,
                error,
                out var reportPath,
                out var overwrite))
        {
            return ExitCodes.InvalidArguments;
        }

        string? normalizedReportPath = null;

        if (reportPath is not null)
        {
            try
            {
                normalizedReportPath =
                    ValidateAndNormalizeReportPath(reportPath);
            }
            catch (Exception exception) when (
                exception is ArgumentException
                or NotSupportedException
                or PathTooLongException)
            {
                error.WriteLine(exception.Message);
                return ExitCodes.InvalidArguments;
            }
        }

        EnvironmentReport report;

        try
        {
            report = EnvironmentReportCollector.Capture();
        }
        catch (InvalidOperationException exception)
        {
            error.WriteLine(exception.Message);
            return ExitCodes.NativeRuntimeLoadFailed;
        }
        catch (PlatformNotSupportedException exception)
        {
            error.WriteLine(exception.Message);
            return ExitCodes.UnexpectedError;
        }
        catch (Exception exception)
        {
            error.WriteLine(
                $"Unable to collect environment information: {exception.Message}");

            return ExitCodes.UnexpectedError;
        }

        WriteHumanReadableReport(
            report,
            output);

        if (normalizedReportPath is null)
        {
            return ExitCodes.Success;
        }

        try
        {
            var writtenPath =
                EnvironmentReportJsonWriter.Write(
                    report,
                    normalizedReportPath,
                    overwrite);

            output.WriteLine();
            output.WriteLine($"Report: {writtenPath}");

            return ExitCodes.Success;
        }
        catch (Exception exception) when (
            exception is IOException
            or UnauthorizedAccessException)
        {
            error.WriteLine(
                $"Unable to write environment report: {exception.Message}");

            return ExitCodes.OutputWriteFailed;
        }
        catch (Exception exception)
        {
            error.WriteLine(
                $"Unexpected environment report error: {exception.Message}");

            return ExitCodes.UnexpectedError;
        }
    }

    private static bool TryParseOptions(
        IReadOnlyList<string> args,
        TextWriter error,
        out string? reportPath,
        out bool overwrite)
    {
        reportPath = null;
        overwrite = false;

        for (var index = 0; index < args.Count; index++)
        {
            var argument = args[index];

            if (string.Equals(
                    argument,
                    "--report",
                    StringComparison.OrdinalIgnoreCase))
            {
                if (reportPath is not null)
                {
                    error.WriteLine(
                        "The --report option can only be specified once.");

                    return false;
                }

                if (index + 1 >= args.Count
                    || string.IsNullOrWhiteSpace(args[index + 1]))
                {
                    error.WriteLine(
                        "The --report option requires a JSON file path.");

                    return false;
                }

                reportPath = args[++index];
                continue;
            }

            if (string.Equals(
                    argument,
                    "--overwrite",
                    StringComparison.OrdinalIgnoreCase))
            {
                if (overwrite)
                {
                    error.WriteLine(
                        "The --overwrite option can only be specified once.");

                    return false;
                }

                overwrite = true;
                continue;
            }

            error.WriteLine(
                $"Unknown environment option: {argument}");

            return false;
        }

        if (overwrite && reportPath is null)
        {
            error.WriteLine(
                "The --overwrite option requires --report.");

            return false;
        }

        return true;
    }

    private static string ValidateAndNormalizeReportPath(
        string reportPath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(reportPath);

        if (!string.Equals(
                Path.GetExtension(reportPath),
                ".json",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "The environment report path must use the .json extension.",
                nameof(reportPath));
        }

        return Path.GetFullPath(reportPath);
    }

    private static void WriteHumanReadableReport(
        EnvironmentReport report,
        TextWriter output)
    {
        output.WriteLine(
            "MarbleTiffProof environment report");

        output.WriteLine(
            $"Generated UTC: {report.GeneratedAtUtc:O}");

        output.WriteLine(
            $"Project: {report.ProjectName}");

        output.WriteLine(
            $"Stage: {report.ProjectStage}");

        output.WriteLine(
            $".NET version: {report.DotNetVersion}");

        output.WriteLine(
            $"Framework: {report.FrameworkDescription}");

        output.WriteLine(
            $"Operating system: {report.OperatingSystemDescription}");

        output.WriteLine(
            $"OS architecture: {report.OperatingSystemArchitecture}");

        output.WriteLine(
            $"Process architecture: {report.ProcessArchitecture}");

        output.WriteLine(
            $"64-bit operating system: {report.Is64BitOperatingSystem}");

        output.WriteLine(
            $"64-bit process: {report.Is64BitProcess}");

        output.WriteLine(
            $"Processor count: {report.ProcessorCount}");

        output.WriteLine(
            $"Machine name: {report.MachineName}");

        output.WriteLine(
            $"Current directory: {report.CurrentDirectory}");

        output.WriteLine(
            $"Working set bytes: {report.WorkingSetBytes}");

        output.WriteLine(
            $"Private memory bytes: {report.PrivateMemoryBytes}");

        output.WriteLine(
            $"Managed heap bytes: {report.ManagedHeapBytes}");

        output.WriteLine(
            $"GC available memory bytes: {report.GcTotalAvailableMemoryBytes}");

        output.WriteLine(
            $"GC high memory threshold bytes: {report.GcHighMemoryLoadThresholdBytes}");

        output.WriteLine(
            $"GC memory load bytes: {report.GcMemoryLoadBytes}");

        output.WriteLine(
            $"GC heap size bytes: {report.GcHeapSizeBytes}");

        output.WriteLine(
            $"GC fragmented bytes: {report.GcFragmentedBytes}");

        output.WriteLine(
            $"NetVips: {report.Vips.NetVipsAssemblyVersion}");

        output.WriteLine(
            $"libvips: {report.Vips.LibVipsVersion}");

        output.WriteLine(
            $"libvips operation count: {report.Vips.OperationCount}");

        output.WriteLine(
            $"TIFF load available: {report.Vips.TiffLoadAvailable}");

        output.WriteLine(
            $"TIFF save available: {report.Vips.TiffSaveAvailable}");

        output.WriteLine(
            $"ICC transform available: {report.Vips.IccTransformAvailable}");

        output.WriteLine("Drives:");

        foreach (var drive in report.Drives)
        {
            output.WriteLine(
                $"  {drive.Name} type={drive.DriveType} ready={drive.IsReady} "
                + $"format={drive.DriveFormat ?? "N/A"} "
                + $"total={drive.TotalSizeBytes?.ToString() ?? "N/A"} "
                + $"free={drive.AvailableFreeSpaceBytes?.ToString() ?? "N/A"}");
        }
    }
}
