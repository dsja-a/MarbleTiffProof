namespace MarbleTiffProof.Cli;

/// <summary>
/// 表示一个已注册的命令行命令。
/// </summary>
/// <param name="Name">标准命令名称。</param>
/// <param name="Description">命令用途说明。</param>
public sealed record CliCommandDefinition(
    string Name,
    string Description);

/// <summary>
/// 提供MarbleTiffProof固定命令目录。
/// </summary>
public static class CliCommandCatalog
{
    private static readonly IReadOnlyList<CliCommandDefinition> Commands =
        Array.AsReadOnly<CliCommandDefinition>(
        [
            new(
                "environment",
                "Inspect the .NET, NetVips and libvips runtime environment."),
            new(
                "generate-test-image",
                "Generate a deterministic coordinate test TIFF."),
            new(
                "inspect",
                "Inspect TIFF metadata without decoding the full image."),
            new(
                "crop",
                "Crop a pixel region from a source image."),
            new(
                "thumbnail",
                "Generate a bounded low-resolution preview image."),
            new(
                "normalize",
                "Convert a source image to the internal tiled BigTIFF format."),
            new(
                "plan",
                "Generate a deterministic tile export plan."),
            new(
                "export",
                "Export tile TIFF files from a global image pipeline."),
            new(
                "verify",
                "Verify exported tile continuity with pixel comparison."),
            new(
                "benchmark",
                "Measure time and memory usage for an operation.")
        ]);

    /// <summary>
    /// 获取全部已注册命令。
    /// </summary>
    public static IReadOnlyList<CliCommandDefinition> All => Commands;

    /// <summary>
    /// 根据命令名称查找命令。
    /// </summary>
    /// <param name="name">待查找的命令名称。</param>
    /// <returns>找到的命令；未找到时返回null。</returns>
    public static CliCommandDefinition? Find(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        return Commands.FirstOrDefault(
            command => string.Equals(
                command.Name,
                name,
                StringComparison.OrdinalIgnoreCase));
    }
}
