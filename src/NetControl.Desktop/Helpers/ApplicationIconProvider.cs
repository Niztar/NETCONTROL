using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using DrawingIcon = System.Drawing.Icon;

namespace NetControl.Desktop.Helpers;

public sealed class ApplicationIconProvider : IApplicationIconProvider
{
    private readonly Dictionary<string, ApplicationIconResult> _cache =
        new(StringComparer.OrdinalIgnoreCase);

    public ApplicationIconResult GetIcon(string executablePath)
    {
        if (_cache.TryGetValue(executablePath, out var cachedResult))
        {
            return cachedResult;
        }

        ApplicationIconResult result;
        try
        {
            using var icon = DrawingIcon.ExtractAssociatedIcon(executablePath);
            if (icon is null)
            {
                result = new ApplicationIconResult(null, "Windows no proporcionó un icono para este ejecutable.");
            }
            else
            {
                BitmapSource bitmap = Imaging.CreateBitmapSourceFromHIcon(
                    icon.Handle,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromWidthAndHeight(32, 32));
                bitmap.Freeze();
                result = new ApplicationIconResult(bitmap, null);
            }
        }
        catch (Exception exception) when (
            exception is ArgumentException
                or IOException
                or UnauthorizedAccessException
                or SecurityException
                or ExternalException
                or Win32Exception)
        {
            result = new ApplicationIconResult(null, exception.Message);
        }

        _cache[executablePath] = result;
        return result;
    }
}
