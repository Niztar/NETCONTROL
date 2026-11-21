using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Media;
using NetControl.Core.Models;
using NetControl.Desktop.Helpers;

namespace NetControl.Desktop.ViewModels;

public sealed class ApplicationItemViewModel : INotifyPropertyChanged
{
    private ManagedApplication _application;
    private bool _isInstalled;

    public ApplicationItemViewModel(
        ManagedApplication application,
        bool isInstalled,
        ApplicationIconResult iconResult)
    {
        _application = application;
        _isInstalled = isInstalled;
        Icon = iconResult.Icon;
        IconError = iconResult.ErrorMessage;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public Guid Id => _application.Id;

    public string Name => _application.Name;

    public string ExecutablePath => _application.ExecutablePath;

    public ImageSource? Icon { get; }

    public string? IconError { get; }

    public bool IsInstalled => _isInstalled;

    public string IconToolTip => IconError is null
        ? Name
        : $"{Name}. No se pudo cargar el icono: {IconError}";

    public string FirewallStatus => "Pendiente · Fase 4";

    public string SourceLabel => _isInstalled ? "Detectada" : "Agregada manualmente";

    public ManagedApplication Application => _application;

    public void MarkInstalled(string detectedName)
    {
        _isInstalled = true;
        _application = _application with { Name = detectedName };
        OnPropertyChanged(nameof(Application));
        OnPropertyChanged(nameof(Name));
        OnPropertyChanged(nameof(IsInstalled));
        OnPropertyChanged(nameof(SourceLabel));
        OnPropertyChanged(nameof(IconToolTip));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
