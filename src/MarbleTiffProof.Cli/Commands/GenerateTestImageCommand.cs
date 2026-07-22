using System.IO;
using MarbleTiffProof.Core.Common;
using MarbleTiffProof.Core.Imaging;
using NetVips;

namespace MarbleTiffProof.Cli.Commands;

public static class GenerateTestImageCommand
{
    public static int Run(
        IReadOnlyList<string> args,
        TextWriter output,
        TextWriter error)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(output);
        ArgumentNullException.ThrowIfNull(error);

        if (!TryParseOptions(args, error, out var width, out var height,
                out var tileSize, out var outputPath, out var overwrite))
        {
            return ExitCodes.InvalidArguments;
        }

        var request = new CoordinateTestImageRequest
        {
            Width = width.GetValueOrDefault(),
            Height = height.GetValueOrDefault(),
            TileSize = tileSize,
            OutputPath = outputPath!,
            Overwrite = overwrite
        };

        try
        {
            request.Validate();
        }
        catch (Exception exception) when (
            exception is ArgumentException
            or ArgumentOutOfRangeException)
        {
            error.WriteLine(exception.Message);
            return ExitCodes.InvalidArguments;
        }

        try
        {
            var result = CoordinateTestImageGenerator.Generate(request);

            output.WriteLine("Coordinate test image generated.");
            output.WriteLine($"Output: {result.OutputPath}");
            output.WriteLine($"Width: {result.Width}");
            output.WriteLine($"Height: {result.Height}");
            output.WriteLine($"Bands: {result.Bands}");
            output.WriteLine($"Band format: {result.BandFormat}");
            output.WriteLine($"Interpretation: {result.Interpretation}");
            output.WriteLine($"Tile size: {result.TileSize}");
            output.WriteLine($"File size bytes: {result.FileSizeBytes}");
            output.WriteLine($"Regular TIFF header: {result.IsRegularTiffHeader}");
            output.WriteLine("Compression: Deflate");
            output.WriteLine("Predictor: Horizontal");
            output.WriteLine("Tiled storage: True");
            output.WriteLine("BigTIFF: False");

            return ExitCodes.Success;
        }
        catch (Exception exception) when (
            exception is ArgumentException
            or ArgumentOutOfRangeException
            or OverflowException
            or NotSupportedException
            or PathTooLongException)
        {
            error.WriteLine(exception.Message);
            return ExitCodes.InvalidArguments;
        }
        catch (InvalidDataException exception)
        {
            error.WriteLine(exception.Message);
            return ExitCodes.OutputValidationFailed;
        }
        catch (Exception exception) when (
            exception is DllNotFoundException
            or BadImageFormatException
            or TypeInitializationException)
        {
            error.WriteLine(exception.Message);
            return ExitCodes.NativeRuntimeLoadFailed;
        }
        catch (Exception exception) when (
            exception is IOException
            or UnauthorizedAccessException
            or VipsException)
        {
            error.WriteLine(exception.Message);
            return ExitCodes.OutputWriteFailed;
        }
        catch (Exception exception)
        {
            error.WriteLine(
                $"Unexpected test image generation error: {exception.Message}");

            return ExitCodes.UnexpectedError;
        }
    }

    private static bool TryParseOptions(
        IReadOnlyList<string> args,
        TextWriter error,
        out int? width,
        out int? height,
        out int tileSize,
        out string? outputPath,
        out bool overwrite)
    {
        width = null;
        height = null;
        tileSize = 512;
        outputPath = null;
        overwrite = false;

        for (var index = 0; index < args.Count; index++)
        {
            var argument = args[index];

            if (string.Equals(argument, "--width", StringComparison.OrdinalIgnoreCase))
            {
                if (width is not null)
                {
                    error.WriteLine("The --width option can only be specified once.");
                    return false;
                }

                if (!TryParseIntArg(args, ref index, "--width", error, out var w))
                    return false;

                width = w;
                continue;
            }

            if (string.Equals(argument, "--height", StringComparison.OrdinalIgnoreCase))
            {
                if (height is not null)
                {
                    error.WriteLine("The --height option can only be specified once.");
                    return false;
                }

                if (!TryParseIntArg(args, ref index, "--height", error, out var h))
                    return false;

                height = h;
                continue;
            }

            if (string.Equals(argument, "--output", StringComparison.OrdinalIgnoreCase))
            {
                if (outputPath is not null)
                {
                    error.WriteLine("The --output option can only be specified once.");
                    return false;
                }

                if (index + 1 >= args.Count
                    || string.IsNullOrWhiteSpace(args[index + 1]))
                {
                    error.WriteLine("The --output option requires a file path.");
                    return false;
                }

                outputPath = Path.GetFullPath(args[++index]);
                continue;
            }

            if (string.Equals(argument, "--tile-size", StringComparison.OrdinalIgnoreCase))
            {
                if (!TryParseIntArg(args, ref index, "--tile-size", error, out var ts))
                    return false;

                tileSize = ts;
                continue;
            }

            if (string.Equals(argument, "--overwrite", StringComparison.OrdinalIgnoreCase))
            {
                if (overwrite)
                {
                    error.WriteLine("The --overwrite option can only be specified once.");
                    return false;
                }

                overwrite = true;
                continue;
            }

            error.WriteLine($"Unknown option: {argument}");
            return false;
        }

        if (width is null)
        {
            error.WriteLine("The --width option is required.");
            return false;
        }

        if (height is null)
        {
            error.WriteLine("The --height option is required.");
            return false;
        }

        if (outputPath is null)
        {
            error.WriteLine("The --output option is required.");
            return false;
        }

        return true;
    }

    private static bool TryParseIntArg(
        IReadOnlyList<string> args,
        ref int index,
        string optionName,
        TextWriter error,
        out int value)
    {
        if (index + 1 >= args.Count
            || !int.TryParse(args[index + 1], out var parsedValue))
        {
            value = 0;
            error.WriteLine($"The {optionName} option requires an integer value.");
            return false;
        }

        value = parsedValue;

        if (value <= 0)
        {
            error.WriteLine($"The {optionName} option requires a positive integer.");
            return false;
        }

        index++;
        return true;
    }
}
