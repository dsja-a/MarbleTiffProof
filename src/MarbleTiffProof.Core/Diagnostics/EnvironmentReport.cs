using MarbleTiffProof.Core.Imaging;

namespace MarbleTiffProof.Core.Diagnostics;

/// <summary>
/// 表示一个磁盘分区或驱动器的空间信息。
/// </summary>
public sealed record DriveSpaceInfo
{
    /// <summary>
    /// 驱动器根目录名称。
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// 驱动器类型。
    /// </summary>
    public required string DriveType { get; init; }

    /// <summary>
    /// 驱动器是否已准备好读取。
    /// </summary>
    public required bool IsReady { get; init; }

    /// <summary>
    /// 文件系统格式。
    /// </summary>
    public string? DriveFormat { get; init; }

    /// <summary>
    /// 驱动器总容量。
    /// </summary>
    public long? TotalSizeBytes { get; init; }

    /// <summary>
    /// 驱动器当前可用空间。
    /// </summary>
    public long? AvailableFreeSpaceBytes { get; init; }
}

/// <summary>
/// 表示MarbleTiffProof运行环境诊断报告。
/// </summary>
public sealed record EnvironmentReport
{
    /// <summary>
    /// 报告生成时间，使用UTC。
    /// </summary>
    public required DateTimeOffset GeneratedAtUtc { get; init; }

    /// <summary>
    /// 项目名称。
    /// </summary>
    public required string ProjectName { get; init; }

    /// <summary>
    /// 项目当前阶段。
    /// </summary>
    public required string ProjectStage { get; init; }

    /// <summary>
    /// 当前.NET运行时版本。
    /// </summary>
    public required string DotNetVersion { get; init; }

    /// <summary>
    /// 当前.NET框架描述。
    /// </summary>
    public required string FrameworkDescription { get; init; }

    /// <summary>
    /// 操作系统描述。
    /// </summary>
    public required string OperatingSystemDescription { get; init; }

    /// <summary>
    /// 操作系统架构。
    /// </summary>
    public required string OperatingSystemArchitecture { get; init; }

    /// <summary>
    /// 当前进程架构。
    /// </summary>
    public required string ProcessArchitecture { get; init; }

    /// <summary>
    /// 操作系统是否为64位。
    /// </summary>
    public required bool Is64BitOperatingSystem { get; init; }

    /// <summary>
    /// 当前进程是否为64位。
    /// </summary>
    public required bool Is64BitProcess { get; init; }

    /// <summary>
    /// 逻辑处理器数量。
    /// </summary>
    public required int ProcessorCount { get; init; }

    /// <summary>
    /// 当前计算机名称。
    /// </summary>
    public required string MachineName { get; init; }

    /// <summary>
    /// 当前工作目录。
    /// </summary>
    public required string CurrentDirectory { get; init; }

    /// <summary>
    /// 当前进程工作集。
    /// </summary>
    public required long WorkingSetBytes { get; init; }

    /// <summary>
    /// 当前进程私有内存。
    /// </summary>
    public required long PrivateMemoryBytes { get; init; }

    /// <summary>
    /// 当前托管堆估算大小。
    /// </summary>
    public required long ManagedHeapBytes { get; init; }

    /// <summary>
    /// GC可使用的总内存。
    /// </summary>
    public required long GcTotalAvailableMemoryBytes { get; init; }

    /// <summary>
    /// GC高内存负载阈值。
    /// </summary>
    public required long GcHighMemoryLoadThresholdBytes { get; init; }

    /// <summary>
    /// 当前GC内存负载。
    /// </summary>
    public required long GcMemoryLoadBytes { get; init; }

    /// <summary>
    /// 当前GC堆大小。
    /// </summary>
    public required long GcHeapSizeBytes { get; init; }

    /// <summary>
    /// 当前GC碎片大小。
    /// </summary>
    public required long GcFragmentedBytes { get; init; }

    /// <summary>
    /// NetVips和libvips运行环境。
    /// </summary>
    public required VipsRuntimeInfo Vips { get; init; }

    /// <summary>
    /// 当前可见驱动器列表。
    /// </summary>
    public required IReadOnlyList<DriveSpaceInfo> Drives { get; init; }
}
