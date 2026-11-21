using System.Windows;
using NetControl.Desktop.Helpers;
using NetControl.Desktop.ViewModels;
using NetControl.Infrastructure.Services;

namespace NetControl.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainWindowViewModel(
            new InstalledApplicationDiscovery(),
            new WindowsExecutableFilePicker(),
            new ApplicationIconProvider());
    }
}
