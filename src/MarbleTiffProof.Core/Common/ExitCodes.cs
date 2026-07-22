namespace MarbleTiffProof.Core.Common;

/// <summary>
/// 定义MarbleTiffProof命令行程序的稳定退出码。
/// </summary>
public static class ExitCodes
{
    /// <summary>
    /// 命令执行成功。
    /// </summary>
    public const int Success = 0;

    /// <summary>
    /// 未分类的意外错误。
    /// </summary>
    public const int UnexpectedError = 1;

    /// <summary>
    /// 命令名称或命令参数无效。
    /// </summary>
    public const int InvalidArguments = 2;

    /// <summary>
    /// 输入文件不存在。
    /// </summary>
    public const int InputFileNotFound = 3;

    /// <summary>
    /// 不支持的图像格式。
    /// </summary>
    public const int UnsupportedImageFormat = 4;

    /// <summary>
    /// 图像读取失败。
    /// </summary>
    public const int ImageReadFailed = 5;

    /// <summary>
    /// 裁切区域超出图像边界。
    /// </summary>
    public const int CropOutOfBounds = 6;

    /// <summary>
    /// 输出文件写入失败。
    /// </summary>
    public const int OutputWriteFailed = 7;

    /// <summary>
    /// 磁盘剩余空间不足。
    /// </summary>
    public const int InsufficientDiskSpace = 8;

    /// <summary>
    /// 配置文件或配置参数无效。
    /// </summary>
    public const int InvalidConfiguration = 9;

    /// <summary>
    /// 连续性验证失败。
    /// </summary>
    public const int ContinuityVerificationFailed = 10;

    /// <summary>
    /// 输出文件校验失败。
    /// </summary>
    public const int OutputValidationFailed = 11;

    /// <summary>
    /// NetVips或libvips原生运行库加载失败。
    /// </summary>
    public const int NativeRuntimeLoadFailed = 12;

    /// <summary>
    /// 命令已注册，但当前开发阶段尚未实现。
    /// </summary>
    public const int CommandNotImplemented = 13;
}
