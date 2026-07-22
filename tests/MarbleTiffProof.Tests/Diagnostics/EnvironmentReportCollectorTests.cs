using MarbleTiffProof.Core;
using MarbleTiffProof.Core.Diagnostics;

namespace MarbleTiffProof.Tests.Diagnostics;

public sealed class EnvironmentReportCollectorTests
{
    private static readonly EnvironmentReport Report =
        EnvironmentReportCollector.Capture();

    [Fact]
    public void Capture_ShouldReportProjectIdentity()
    {
        Assert.Equal(
            ProjectIdentity.Name,
            Report.ProjectName);

        Assert.Equal(
            ProjectIdentity.Stage,
            Report.ProjectStage);

        Assert.NotEqual(
            default,
            Report.GeneratedAtUtc);
    }

    [Fact]
    public void Capture_ShouldReportCurrentRuntimeAndArchitecture()
    {
        Assert.NotEmpty(Report.DotNetVersion);
        Assert.NotEmpty(Report.FrameworkDescription);
        Assert.NotEmpty(Report.OperatingSystemDescription);
        Assert.Equal("X64", Report.ProcessArchitecture);
        Assert.True(Report.Is64BitOperatingSystem);
        Assert.True(Report.Is64BitProcess);
        Assert.True(Report.ProcessorCount > 0);
        Assert.NotEmpty(Report.MachineName);
        Assert.NotEmpty(Report.CurrentDirectory);
    }

    [Fact]
    public void Capture_ShouldReportNonNegativeMemoryValues()
    {
        Assert.True(Report.WorkingSetBytes > 0);
        Assert.True(Report.PrivateMemoryBytes > 0);
        Assert.True(Report.ManagedHeapBytes >= 0);
        Assert.True(
            Report.GcTotalAvailableMemoryBytes > 0);
        Assert.True(
            Report.GcHighMemoryLoadThresholdBytes > 0);
        Assert.True(Report.GcMemoryLoadBytes >= 0);
        Assert.True(Report.GcHeapSizeBytes >= 0);
        Assert.True(Report.GcFragmentedBytes >= 0);
    }

    [Fact]
    public void Capture_ShouldReportExpectedVipsCapabilities()
    {
        Assert.StartsWith(
            "3.2.0",
            Report.Vips.NetVipsAssemblyVersion);

        Assert.Equal(
            "8.18.4",
            Report.Vips.LibVipsVersion);

        Assert.True(Report.Vips.OperationCount > 0);
        Assert.True(Report.Vips.TiffLoadAvailable);
        Assert.True(Report.Vips.TiffSaveAvailable);
        Assert.True(Report.Vips.IccTransformAvailable);
    }

    [Fact]
    public void Capture_ShouldReportVisibleDrives()
    {
        Assert.NotEmpty(Report.Drives);

        Assert.Equal(
            Report.Drives.Count,
            Report.Drives
                .Select(drive => drive.Name)
                .Distinct(
                    StringComparer.OrdinalIgnoreCase)
                .Count());

        Assert.All(
            Report.Drives,
            drive =>
            {
                Assert.False(
                    string.IsNullOrWhiteSpace(drive.Name));

                Assert.False(
                    string.IsNullOrWhiteSpace(
                        drive.DriveType));

                if (drive.IsReady)
                {
                    Assert.True(
                        drive.TotalSizeBytes > 0);

                    Assert.True(
                        drive.AvailableFreeSpaceBytes >= 0);
                }
            });
    }
}
