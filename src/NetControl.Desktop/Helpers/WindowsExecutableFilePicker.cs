using Microsoft.Win32;
using System.Windows;

namespace NetControl.Desktop.Helpers;

public sealed class WindowsExecutableFilePicker : IExecutableFilePicker
{
    public string? PickExecutable()
    {
        var dialog = new OpenFileDialog
        {
            Title = "Seleccionar aplicación",
            Filter = "Aplicaciones ejecutables (*.exe)|*.exe",
            CheckFileExists = true,
            CheckPathExists = true,
            Multiselect = false,
            ValidateNames = true
        };

        var owner = Application.Current?.MainWindow;
        var result = owner is null ? dialog.ShowDialog() : dialog.ShowDialog(owner);
        return result == true ? dialog.FileName : null;
    }
}
