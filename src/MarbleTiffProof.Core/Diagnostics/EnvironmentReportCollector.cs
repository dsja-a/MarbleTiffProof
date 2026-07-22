using System.Diagnostics;
using System.Runtime.InteropServices;
using MarbleTiffProof.Core.Imaging;

namespace MarbleTiffProof.Core.Diagnostics;

/// <summary>
/// 收集当前Windows进程的环境诊断信息。
/// </summary>
public static class EnvironmentReportCollector
{
    /// <summary>
    /// 收集当前运行环境报告。
    /// </summary>
    /// <returns>环境诊断报告。</returns>
    /// <exception cref="PlatformNotSupportedException">
    /// 当前操作系统不是Windows时抛出。
    /// </exception>
    public static EnvironmentReport Capture()
    {
        if (!OperatingSystem.IsWindows())
        {
            throw new PlatformNotSupportedException(
                "MarbleTiffProof validation currently supports Windows only.");
        }

        using var process = Process.GetCurrentProcess();
        process.Refresh();

        var gcInfo = GC.GetGCMemoryInfo();
        var vips = VipsRuntimeInfo.Capture();

        var drives = DriveInfo.GetDrives()
            .OrderBy(
                drive => drive.Name,
                StringComparer.OrdinalIgnoreCase)
            .Select(CaptureDrive)
            .ToArray();

        return new EnvironmentReport
        {
            GeneratedAtUtc = DateTimeOffset.UtcNow,
            ProjectName = ProjectIdentity.Name,
            ProjectStage = ProjectIdentity.Stage,
            DotNetVersion = Environment.Version.ToString(),
            FrameworkDescription =
                RuntimeInformation.FrameworkDescription,
            OperatingSystemDescription =
                RuntimeInformation.OSDescription,
            OperatingSystemArchitecture =
                RuntimeInformation.OSArchitecture.ToString(),
            ProcessArchitecture =
                RuntimeInformation.ProcessArchitecture.ToString(),
            Is64BitOperatingSystem =
                Environment.Is64BitOperatingSystem,
            Is64BitProcess =
                Environment.Is64BitProcess,
            ProcessorCount =
                Environment.ProcessorCount,
            MachineName =
                Environment.MachineName,
            CurrentDirectory =
                Environment.CurrentDirectory,
            WorkingSetBytes =
                process.WorkingSet64,
            PrivateMemoryBytes =
                process.PrivateMemorySize64,
            ManagedHeapBytes =
                GC.GetTotalMemory(forceFullCollection: false),
            GcTotalAvailableMemoryBytes =
                gcInfo.TotalAvailableMemoryBytes,
            GcHighMemoryLoadThresholdBytes =
                gcInfo.HighMemoryLoadThresholdBytes,
            GcMemoryLoadBytes =
                gcInfo.MemoryLoadBytes,
            GcHeapSizeBytes =
                gcInfo.HeapSizeBytes,
            GcFragmentedBytes =
                gcInfo.FragmentedBytes,
            Vips = vips,
            Drives = drives
        };
    }

    private static DriveSpaceInfo CaptureDrive(
        DriveInfo drive)
    {
        try
        {
            if (!drive.IsReady)
            {
                return CreateUnavailableDrive(drive);
            }

            return new DriveSpaceInfo
            {
                Name = drive.Name,
                DriveType = drive.DriveType.ToString(),
                IsReady = true,
                DriveFormat = drive.DriveFormat,
                TotalSizeBytes = drive.TotalSize,
                AvailableFreeSpaceBytes =
                    drive.AvailableFreeSpace
            };
        }
        catch (Exception exception) when (
            exception is IOException
            or UnauthorizedAccessException)
        {
            return CreateUnavailableDrive(drive);
        }
    }

    private static DriveSpaceInfo CreateUnavailableDrive(
        DriveInfo drive)
    {
        return new DriveSpaceInfo
        {
            Name = drive.Name,
            DriveType = drive.DriveType.ToString(),
            IsReady = false,
            DriveFormat = null,
            TotalSizeBytes = null,
            AvailableFreeSpaceBytes = null
        };
    }
}
