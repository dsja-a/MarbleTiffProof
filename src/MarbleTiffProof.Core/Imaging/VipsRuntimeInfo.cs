using System.Reflection;

namespace MarbleTiffProof.Core.Imaging;

/// <summary>
/// 表示当前进程中的NetVips和libvips运行环境。
/// </summary>
public sealed record VipsRuntimeInfo
{
    /// <summary>
    /// NetVips托管程序集版本。
    /// </summary>
    public required string NetVipsAssemblyVersion { get; init; }

    /// <summary>
    /// libvips原生库版本。
    /// </summary>
    public required string LibVipsVersion { get; init; }

    /// <summary>
    /// 当前进程是否为64位进程。
    /// </summary>
    public required bool Is64BitProcess { get; init; }

    /// <summary>
    /// 当前libvips可用操作数量。
    /// </summary>
    public required int OperationCount { get; init; }

    /// <summary>
    /// 是否支持TIFF读取。
    /// </summary>
    public required bool TiffLoadAvailable { get; init; }

    /// <summary>
    /// 是否支持TIFF保存。
    /// </summary>
    public required bool TiffSaveAvailable { get; init; }

    /// <summary>
    /// 是否支持ICC颜色转换。
    /// </summary>
    public required bool IccTransformAvailable { get; init; }

    /// <summary>
    /// 读取当前NetVips和libvips运行环境。
    /// </summary>
    /// <returns>运行环境信息。</returns>
    /// <exception cref="InvalidOperationException">
    /// NetVips托管程序集或libvips原生运行库无法正确加载时抛出。
    /// </exception>
    public static VipsRuntimeInfo Capture()
    {
        try
        {
            var assembly = typeof(global::NetVips.NetVips).Assembly;

            var assemblyVersion =
                assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                    ?.InformationalVersion
                ?? assembly.GetName().Version?.ToString()
                ?? "Unknown";

            var major = global::NetVips.NetVips.Version(0);
            var minor = global::NetVips.NetVips.Version(1);
            var patch = global::NetVips.NetVips.Version(2);

            var operations = global::NetVips.NetVips.GetOperations();

            return new VipsRuntimeInfo
            {
                NetVipsAssemblyVersion = assemblyVersion,
                LibVipsVersion = $"{major}.{minor}.{patch}",
                Is64BitProcess = Environment.Is64BitProcess,
                OperationCount = operations.Count,
                TiffLoadAvailable = operations.Contains(
                    "tiffload",
                    StringComparer.Ordinal),
                TiffSaveAvailable = operations.Contains(
                    "tiffsave",
                    StringComparer.Ordinal),
                IccTransformAvailable = operations.Contains(
                    "icc_transform",
                    StringComparer.Ordinal)
            };
        }
        catch (Exception exception) when (
            exception is DllNotFoundException
            or BadImageFormatException
            or TypeInitializationException)
        {
            throw new InvalidOperationException(
                "无法加载NetVips或Windows x64 libvips原生运行库。",
                exception);
        }
    }
}
