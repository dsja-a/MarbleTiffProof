using System.Text;
using System.Text.Json;

namespace MarbleTiffProof.Core.Diagnostics;

/// <summary>
/// 将环境诊断报告安全写入JSON文件。
/// </summary>
public static class EnvironmentReportJsonWriter
{
    private static readonly JsonSerializerOptions JsonOptions =
        new()
        {
            WriteIndented = true,
            PropertyNamingPolicy =
                JsonNamingPolicy.CamelCase
        };

    /// <summary>
    /// 将报告先写入.part文件，验证后再改为正式文件。
    /// </summary>
    /// <param name="report">环境报告。</param>
    /// <param name="outputPath">目标JSON路径。</param>
    /// <param name="overwrite">是否允许覆盖已有文件。</param>
    /// <returns>正式文件的完整路径。</returns>
    public static string Write(
        EnvironmentReport report,
        string outputPath,
        bool overwrite)
    {
        ArgumentNullException.ThrowIfNull(report);
        ArgumentException.ThrowIfNullOrWhiteSpace(outputPath);

        if (!string.Equals(
                Path.GetExtension(outputPath),
                ".json",
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ArgumentException(
                "Environment report output must use the .json extension.",
                nameof(outputPath));
        }

        var fullPath = Path.GetFullPath(outputPath);
        var directory = Path.GetDirectoryName(fullPath);

        if (string.IsNullOrWhiteSpace(directory))
        {
            throw new ArgumentException(
                "Unable to determine the report output directory.",
                nameof(outputPath));
        }

        Directory.CreateDirectory(directory);

        var temporaryPath = $"{fullPath}.part";

        if (!overwrite && File.Exists(fullPath))
        {
            throw new IOException(
                $"The report file already exists: {fullPath}");
        }

        if (!overwrite && File.Exists(temporaryPath))
        {
            throw new IOException(
                $"The partial report file already exists: {temporaryPath}");
        }

        if (overwrite && File.Exists(temporaryPath))
        {
            File.Delete(temporaryPath);
        }

        try
        {
            var json = JsonSerializer.Serialize(
                report,
                JsonOptions);

            File.WriteAllText(
                temporaryPath,
                json,
                new UTF8Encoding(
                    encoderShouldEmitUTF8Identifier: false));

            using (var document = JsonDocument.Parse(
                       File.ReadAllText(
                           temporaryPath,
                           Encoding.UTF8)))
            {
                _ = document.RootElement.ValueKind;
            }

            File.Move(
                temporaryPath,
                fullPath,
                overwrite);

            return fullPath;
        }
        catch
        {
            if (File.Exists(temporaryPath))
            {
                File.Delete(temporaryPath);
            }

            throw;
        }
    }
}
