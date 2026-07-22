using NetVips;

namespace MarbleTiffProof.Core.Imaging;

public static class CoordinateTestImageGenerator
{
    private const int MinorGridInterval = 256;
    private const int MajorGridInterval = 1024;
    private const double MinorGray = 64;
    private const double MajorWhite = 255;
    private const int MarkerSize = 5;
    private const int MarkerMargin = 10;
    private const int OriginMarkerSize = 9;
    private const int OriginInnerSize = 3;
    private const int OriginInnerOffset = 3;

    public static CoordinateTestImageResult Generate(CoordinateTestImageRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        request.Validate();

        var tempPath = request.OutputPath + ".part";

        try
        {
            if (!request.Overwrite && File.Exists(request.OutputPath))
                throw new InvalidOperationException(
                    $"Output file already exists: {request.OutputPath}");

            using var image = BuildImage(request.Width, request.Height);

            SaveImage(image, tempPath, request.TileSize);

            var validationPassed = ValidateSavedFile(
                tempPath, request.Width, request.Height);

            File.Move(tempPath, request.OutputPath, overwrite: true);

            var fileInfo = new FileInfo(request.OutputPath);

            return new CoordinateTestImageResult
            {
                OutputPath = request.OutputPath,
                Width = request.Width,
                Height = request.Height,
                TileSize = request.TileSize,
                FileSizeBytes = fileInfo.Length,
                ValidationPassed = validationPassed
            };
        }
        catch
        {
            if (File.Exists(tempPath))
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

        using var minorX = (xBand % MinorGridInterval).Equal(0);
        using var minorY = (yBand % MinorGridInterval).Equal(0);
        using var minorMask = minorX | minorY;

        var withMinorGrid = minorMask.Ifthenelse(
            new double[] { MinorGray, MinorGray, MinorGray }, baseImage);

        using var majorX = (xBand % MajorGridInterval).Equal(0);
        using var majorY = (yBand % MajorGridInterval).Equal(0);
        using var majorMask = majorX | majorY;

        var withGrids = majorMask.Ifthenelse(
            new double[] { MajorWhite, MajorWhite, MajorWhite }, withMinorGrid);

        var image = withGrids.Copy(interpretation: Enums.Interpretation.Srgb);

        image = image.Mutate(m =>
        {
            DrawCornerMarkers(m, width, height);
            DrawOriginMarker(m);
        });

        return image;
    }

    private static void DrawCornerMarkers(MutableImage image, int width, int height)
    {
        image.DrawRect(
            [255, 0, 0], MarkerMargin, MarkerMargin,
            MarkerSize, MarkerSize, fill: true);

        image.DrawRect(
            [0, 255, 0], width - MarkerMargin - MarkerSize, MarkerMargin,
            MarkerSize, MarkerSize, fill: true);

        image.DrawRect(
            [0, 0, 255], MarkerMargin, height - MarkerMargin - MarkerSize,
            MarkerSize, MarkerSize, fill: true);

        image.DrawRect(
            [255, 255, 0], width - MarkerMargin - MarkerSize, height - MarkerMargin - MarkerSize,
            MarkerSize, MarkerSize, fill: true);
    }

    private static void DrawOriginMarker(MutableImage image)
    {
        image.DrawRect(
            [0, 0, 0], 0, 0,
            OriginMarkerSize, OriginMarkerSize, fill: true);

        image.DrawRect(
            [255, 255, 255], OriginInnerOffset, OriginInnerOffset,
            OriginInnerSize, OriginInnerSize, fill: true);
    }

    private static void SaveImage(Image image, string path, int tileSize)
    {
        image.Tiffsave(path,
            compression: Enums.ForeignTiffCompression.Deflate,
            tile: true,
            tileWidth: tileSize,
            tileHeight: tileSize,
            level: 6);
    }

    private static bool ValidateSavedFile(
        string path, int expectedWidth, int expectedHeight)
    {
        try
        {
            using var saved = Image.NewFromFile(
                path, memory: true);

            if (saved.Width != expectedWidth)
                return false;

            if (saved.Height != expectedHeight)
                return false;

            if (saved.Bands != 3)
                return false;

            if (saved.Format != Enums.BandFormat.Uchar)
                return false;

            if (!ValidatePixel(saved, 100, 100, 100, 100, 200))
                return false;

            if (!ValidatePixel(saved, 3, 3, 255, 255, 255))
                return false;

            if (!ValidatePixel(saved, 0, 0, 0, 0, 0))
                return false;

            if (!ValidatePixel(saved, 10, 10, 255, 0, 0))
                return false;

            return true;
        }
        catch
        {
            return false;
        }
    }

    private static bool ValidatePixel(
        Image image, int x, int y,
        double expectedR, double expectedG, double expectedB)
    {
        var pixel = image.Getpoint(x, y);

        if (pixel.Length != 3)
            return false;

        return Math.Abs(pixel[0] - expectedR) < 1
            && Math.Abs(pixel[1] - expectedG) < 1
            && Math.Abs(pixel[2] - expectedB) < 1;
    }
}
