using MarbleTiffProof.Core.Common;

namespace MarbleTiffProof.Tests.Common;

public sealed class ExitCodesTests
{
    [Fact]
    public void ExitCodes_ShouldKeepStablePublicValues()
    {
        Assert.Equal(0, ExitCodes.Success);
        Assert.Equal(1, ExitCodes.UnexpectedError);
        Assert.Equal(2, ExitCodes.InvalidArguments);
        Assert.Equal(3, ExitCodes.InputFileNotFound);
        Assert.Equal(4, ExitCodes.UnsupportedImageFormat);
        Assert.Equal(5, ExitCodes.ImageReadFailed);
        Assert.Equal(6, ExitCodes.CropOutOfBounds);
        Assert.Equal(7, ExitCodes.OutputWriteFailed);
        Assert.Equal(8, ExitCodes.InsufficientDiskSpace);
        Assert.Equal(9, ExitCodes.InvalidConfiguration);
        Assert.Equal(10, ExitCodes.ContinuityVerificationFailed);
        Assert.Equal(11, ExitCodes.OutputValidationFailed);
        Assert.Equal(12, ExitCodes.NativeRuntimeLoadFailed);
        Assert.Equal(13, ExitCodes.CommandNotImplemented);
    }

    [Fact]
    public void ExitCodes_ShouldAllBeUnique()
    {
        var values = new[]
        {
            ExitCodes.Success,
            ExitCodes.UnexpectedError,
            ExitCodes.InvalidArguments,
            ExitCodes.InputFileNotFound,
            ExitCodes.UnsupportedImageFormat,
            ExitCodes.ImageReadFailed,
            ExitCodes.CropOutOfBounds,
            ExitCodes.OutputWriteFailed,
            ExitCodes.InsufficientDiskSpace,
            ExitCodes.InvalidConfiguration,
            ExitCodes.ContinuityVerificationFailed,
            ExitCodes.OutputValidationFailed,
            ExitCodes.NativeRuntimeLoadFailed,
            ExitCodes.CommandNotImplemented
        };

        Assert.Equal(values.Length, values.Distinct().Count());
    }
}
