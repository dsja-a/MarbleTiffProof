using System.IO;
using NetVips;

namespace MarbleTiffProof.Core.Imaging;

public static class CoordinateTestImageGenerator
{
    private const int MinorGridInterval = 256;
    private const int MinorGridThickness = 2;

    private const int MajorGridInterval = 1024;
    private const int MajorGridThickness = 6;

    private const double MinorGray = 64;
    private const double MajorWhite = 255;

    public static CoordinateTestImageResult Generate(CoordinateTestImageRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Validate();

        var tempPath = request.OutputPath + ".part";
        var partCreated = false;

        try
        {
            if (!request.Overwrite && File.Exists(request.OutputPath))
                throw new IOException(
                    $"Output file already exists: {request.OutputPath}");

            if (!request.Overwrite && File.Exists(tempPath))
                throw new IOException(
                    $"Temporary file already exists: {tempPath}");

            using var image = BuildImage(
                request.Width, request.Height);

            SaveImage(image, tempPath, request.TileSize);
            partCreated = true;

            var partInfo = new FileInfo(tempPath);

            if (!partInfo.Exists || partInfo.Length == 0)
                throw new InvalidDataException(
                    "Temporary output file is empty or missing.");

            if (!HasRegularTiffHeader(tempPath))
                throw new InvalidDataException(
                    "Output is not a regular TIFF file.");

            using var saved = Image.NewFromFile(tempPath, memory: true);

            if (saved.Width != request.Width)
                throw new InvalidDataException(
                    $"Width mismatch: expected {request.Width}, got {saved.Width}.");

            if (saved.Height != request.Height)
                throw new InvalidDataException(
                    $"Height mismatch: expected {request.Height}, got {saved.Height}.");

            if (saved.Bands != 3)
                throw new InvalidDataException(
                    $"Bands mismatch: expected 3, got {saved.Bands}.");

            if (saved.Format != Enums.BandFormat.Uchar)
                throw new InvalidDataException(
                    $"Format mismatch: expected Uchar, got {saved.Format}.");

            if (saved.Interpretation != Enums.Interpretation.Srgb)
                throw new InvalidDataException(
                    $"Interpretation mismatch: expected Srgb, got {saved.Interpretation}.");

            ValidateAllPixels(saved, request.Width, request.Height);

            File.Move(tempPath, request.OutputPath,
                overwrite: request.Overwrite);

            var fileInfo = new FileInfo(request.OutputPath);

            return new CoordinateTestImageResult
            {
                OutputPath = request.OutputPath,
                Width = request.Width,
                Height = request.Height,
                TileSize = request.TileSize,
                Bands = saved.Bands,
                BandFormat = saved.Format,
                Interpretation = saved.Interpretation,
                FileSizeBytes = fileInfo.Length,
                IsRegularTiffHeader = true
            };
        }
        catch
        {
            if (partCreated && File.Exists(tempPath))
                File.Delete(tempPath);

            throw;
        }
    }

    private static Image BuildImage(int width, int height)
    {
        using var xy = Image.Xyz(width, height);
        using var xBand = xy[0];
        using var yBand = xy[1];

        using var r = xBand % 256;
        using var g = yBand % 256;
        using var b = (xBand + yBand) % 256;

        using var baseImage = r
            .Bandjoin(g)
            .Bandjoin(b)
            .Cast(Enums.BandFormat.Uchar);

        using var minorXMod = xBand % MinorGridInterval;
        using var minorYMod = yBand % MinorGridInterval;
        using var minorX = minorXMod < MinorGridThickness;
        using var minorY = minorYMod < MinorGridThickness;
        using var minorMask = minorX | minorY;

        var withMinorGrid = minorMask.Ifthenelse(
            new double[] { MinorGray, MinorGray, MinorGray }, baseImage);

        using var majorXMod = xBand % MajorGridInterval;
        using var majorYMod = yBand % MajorGridInterval;
        using var majorX = majorXMod < MajorGridThickness;
        using var majorY = majorYMod < MajorGridThickness;
        using var majorMask = majorX | majorY;

        var withGrids = majorMask.Ifthenelse(
            new double[] { MajorWhite, MajorWhite, MajorWhite }, withMinorGrid);

        var withSrgb = withGrids.Copy(interpretation: Enums.Interpretation.Srgb);

        var markerSize = Math.Min(
            128,
            Math.Min(width / 4, height / 4));

        var originOuterSize = Math.Min(64, markerSize);
        var originInnerSize = Math.Min(32, originOuterSize);

        var image = withSrgb.Mutate(m =>
        {
            m.DrawRect(
                [255, 0, 0], 0, 0,
                markerSize, markerSize, fill: true);

            m.DrawRect(
                [0, 255, 0], width - markerSize, 0,
                markerSize, markerSize, fill: true);

            m.DrawRect(
                [0, 0, 255], 0, height - markerSize,
                markerSize, markerSize, fill: true);

            m.DrawRect(
                [255, 255, 0], width - markerSize, height - markerSize,
                markerSize, markerSize, fill: true);

            m.DrawRect(
                [0, 0, 0], 0, 0,
                originOuterSize, originOuterSize, fill: true);

            m.DrawRect(
                [255, 255, 255], 0, 0,
                originInnerSize, originInnerSize, fill: true);
        });

        return image;
    }

    private static void SaveImage(Image image, string path, int tileSize)
    {
        image.Tiffsave(path,
            compression: Enums.ForeignTiffCompression.Deflate,
            predictor: Enums.ForeignTiffPredictor.Horizontal,
            tile: true,
            tileWidth: tileSize,
            tileHeight: tileSize,
            pyramid: false,
            bigtiff: false,
            level: 6);
    }

    private static bool HasRegularTiffHeader(string path)
    {
        Span<byte> header = stackalloc byte[4];

        using var stream = File.OpenRead(path);

        if (stream.Read(header) != 4)
            return false;

        if (header[0] == 0x49 && header[1] == 0x49
            && header[2] == 0x2A && header[3] == 0x00)
            return true;

        if (header[0] == 0x4D && header[1] == 0x4D
            && header[2] == 0x00 && header[3] == 0x2A)
            return true;

        return false;
    }

    private static void ValidateAllPixels(
        Image image, int width, int height)
    {
        ValidatePixel(image, 333, 155, 77, 155, 232);

        if (width > 258 && height > 333)
        {
            ValidatePixel(image, 256, 333, 64, 64, 64);
            ValidatePixel(image, 257, 333, 64, 64, 64);
            ValidatePixel(image, 258, 333, 2, 77, 79);
        }

        if (width > 1030 && height > 333)
        {
            ValidatePixel(image, 1024, 333, 255, 255, 255);
            ValidatePixel(image, 1029, 333, 255, 255, 255);
            ValidatePixel(image, 1030, 333, 6, 77, 83);
        }

        var markerSize = Math.Min(
            128,
            Math.Min(width / 4, height / 4));

        if (markerSize > 100)
        {
            ValidatePixel(image, 100, 100, 255, 0, 0);
            ValidatePixel(image, width - 100, 100, 0, 255, 0);
            ValidatePixel(image, 100, height - 100, 0, 0, 255);
            ValidatePixel(image, width - 100, height - 100, 255, 255, 0);
        }

        var originOuterSize = Math.Min(64, markerSize);
        var originInnerSize = Math.Min(32, originOuterSize);

        ValidatePixel(image, originInnerSize - 1, originInnerSize - 1,
            255, 255, 255);

        ValidatePixel(image, originOuterSize - 1, originOuterSize - 1,
            0, 0, 0);
    }

    private static void ValidatePixel(
        Image image, int x, int y,
        double expectedR, double expectedG, double expectedB)
    {
        var pixel = image.Getpoint(x, y);

        if (pixel.Length != 3
            || Math.Abs(pixel[0] - expectedR) >= 1
            || Math.Abs(pixel[1] - expectedG) >= 1
            || Math.Abs(pixel[2] - expectedB) >= 1)
        {
            throw new InvalidDataException(
                $"Pixel at ({x},{y}): expected RGB({expectedR},{expectedG},{expectedB}), " +
                $"got RGB({pixel[0]},{pixel[1]},{pixel[2]}).");
        }
    }
}
