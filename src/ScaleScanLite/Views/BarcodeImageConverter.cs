using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using ScaleScanLite.Core.Logic;

namespace ScaleScanLite.Views;

/// <summary>
/// Đổi chuỗi (mã PO) thành hình mã vạch Code 128 để hiển thị bằng Image (đặt Stretch="None").
/// ConverterParameter: "độ rộng 1 module (px),chiều cao (px)", mặc định "2,50". Có 10 module trắng mỗi bên để máy quét đọc được.
/// </summary>
public sealed class BarcodeImageConverter : IValueConverter
{
    private const int QuietModules = 10;

    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value is not string text || !Code128.TryEncode(text.Trim(), out var widths))
            return null;

        double module = 2, height = 50;
        if (parameter is string p)
        {
            var parts = p.Split(',');
            if (parts.Length > 0 && double.TryParse(parts[0], NumberStyles.Float, CultureInfo.InvariantCulture, out var m) && m > 0) module = m;
            if (parts.Length > 1 && double.TryParse(parts[1], NumberStyles.Float, CultureInfo.InvariantCulture, out var h) && h > 0) height = h;
        }

        int totalModules = widths.Sum() + 2 * QuietModules;
        var bars = new GeometryGroup();
        double x = QuietModules * module;
        for (int i = 0; i < widths.Length; i++)
        {
            double w = widths[i] * module;
            if (i % 2 == 0)   // vị trí chẵn là vạch đen
                bars.Children.Add(new RectangleGeometry(new Rect(x, 0, w, height)));
            x += w;
        }

        var drawing = new DrawingGroup();
        drawing.Children.Add(new GeometryDrawing(Brushes.White, null, new RectangleGeometry(new Rect(0, 0, totalModules * module, height))));
        drawing.Children.Add(new GeometryDrawing(Brushes.Black, null, bars));

        var image = new DrawingImage(drawing);
        image.Freeze();
        return image;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotSupportedException();
}
