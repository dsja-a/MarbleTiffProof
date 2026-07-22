using MarbleTiffProof.Core.Imaging;

namespace MarbleTiffProof.Tests.Imaging;

public sealed class VipsRuntimeInfoTests
{
    private static readonly VipsRuntimeInfo Runtime =
        VipsRuntimeInfo.Capture();

    [Fact]
    public void Capture_ShouldReportExpectedManagedNetVipsVersion()
    {
        Assert.StartsWith("3.2.0", Runtime.NetVipsAssemblyVersion);
    }

    [Fact]
    public void Capture_ShouldReportExpectedLibVipsVersion()
    {
        Assert.Equal("8.18.4", Runtime.LibVipsVersion);
    }

    [Fact]
    public void Capture_ShouldRunInside64BitProcess()
    {
        Assert.True(Runtime.Is64BitProcess);
    }

    [Fact]
    public void Capture_ShouldFindAvailableOperations()
    {
        Assert.True(Runtime.OperationCount > 0);
    }

    [Fact]
    public void Capture_ShouldFindTiffLoadOperation()
    {
        Assert.True(Runtime.TiffLoadAvailable);
    }

    [Fact]
    public void Capture_ShouldFindTiffSaveOperation()
    {
        Assert.True(Runtime.TiffSaveAvailable);
    }

    [Fact]
    public void Capture_ShouldFindIccTransformOperation()
    {
        Assert.True(Runtime.IccTransformAvailable);
    }
}
