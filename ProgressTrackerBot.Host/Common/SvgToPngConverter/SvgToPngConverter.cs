using SkiaSharp;
using Svg.Skia;

namespace ProgressTrackerBot.Host.Common.SvgToPngConverter;

internal class SvgToPngConverter : ISvgToPngConverter
{
    public byte[] Convert(string svg)
    {
        using var svgStream = new MemoryStream(
            System.Text.Encoding.UTF8.GetBytes(svg));

        var skSvg = new SKSvg();
        skSvg.Load(svgStream);

        var picture = skSvg.Picture;
        if (picture is null)
        {
            return [];
        }

        var bounds = picture.CullRect;

        var width = (int)Math.Ceiling(bounds.Width);
        var height = (int)Math.Ceiling(bounds.Height);

        using var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);

        canvas.Clear(SKColors.Transparent);
        canvas.DrawPicture(picture);

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);

        return data.ToArray();
    }
}