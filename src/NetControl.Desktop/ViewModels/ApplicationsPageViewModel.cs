using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Security;
using System.Windows.Data;
using System.Windows.Input;
using NetControl.Core.Abstractions;
using NetControl.Core.Models;
using NetControl.Desktop.Helpers;

namespace NetControl.Desktop.ViewModels;

public sealed class ApplicationsPageViewModel : PageViewModel, INotifyPropertyChanged
{
    private readonly IInstalledApplicationDiscovery _applicationDiscovery;
    private readonly IExecutableFilePicker _filePicker;
    private readonly IApplicationIconProvider _iconProvider;
    private readonly Dictionary<string, ApplicationItemViewModel> _applicationsByPath =
        new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<string> _dismissedPaths = new(StringComparer.OrdinalIgnoreCase);
    private bool _hasScannedInstalledApplications;
    private string _searchText = string.Empty;
    private string _statusMessage =
        "Detecta aplicaciones instaladas o agrega un archivo .exe. La lista se conserva durante esta sesión.";
    private string? _errorMessage;
    private ApplicationSourceFilterOption _selectedSourceFilter;

    public ApplicationsPageViewModel(
        IInstalledApplicationDiscovery applicationDiscovery,
        IExecutableFilePicker filePicker,
        IApplicationIconProvider iconProvider)
        : base("Aplicaciones", "Busca ejecutables, revisa su origen y administra la lista de esta sesión.")
    {
        _applicationDiscovery = applicationDiscovery;
        _filePicker = filePicker;
        _iconProvider = iconProvider;

        Applications = [];
        FilteredApplications = CollectionViewSource.GetDefaultView(Applications);
        FilteredApplications.Filter = MatchesFilter;

        SourceFilters =
        [
            new ApplicationSourceFilterOption("Todas", ApplicationSourceFilter.All),
            new ApplicationSourceFilterOption("Detectadas", ApplicationSourceFilter.Installed),
            new ApplicationSourceFilterOption("Agregadas manualmente", ApplicationSourceFilter.ManuallyAdded)
        ];
        _selectedSourceFilter = SourceFilters[0];

        DetectInstalledCommand = new RelayCommand(_ => DetectInstalledApplications());
        AddExecutableCommand = new RelayCommand(_ => AddExecutable());
        RemoveApplicationCommand = new RelayCommand(
            RemoveApplication);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<ApplicationItemViewModel> Applications { get; }

    public ICollectionView FilteredApplications { get; }

    public ObservableCollection<ApplicationSourceFilterOption> SourceFilters { get; }

    public ICommand DetectInstalledCommand { get; }

    public ICommand AddExecutableCommand { get; }

    public ICommand RemoveApplicationCommand { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (_searchText == value)
            {
                return;
            }

            _searchText = value;
            OnPropertyChanged();
            FilteredApplications.Refresh();
        }
    }

    public ApplicationSourceFilterOption SelectedSourceFilter
    {
        get => _selectedSourceFilter;
        set
        {
            if (Equals(_selectedSourceFilter, value))
            {
                return;
            }

            _selectedSourceFilter = value;
            OnPropertyChanged();
            FilteredApplications.Refresh();
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (_statusMessage == value)
            {
                return;
            }

            _statusMessage = value;
            OnPropertyChanged();
        }
    }

    public string? ErrorMessage
    {
        get => _errorMessage;
        private set
        {
            if (_errorMessage == value)
            {
                return;
            }

            _errorMessage = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(HasError));
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public void EnsureInstalledApplicationsLoaded()
    {
        if (!_hasScannedInstalledApplications)
        {
            DetectInstalledApplications();
        }
    }

    private void DetectInstalledApplications()
    {
        _hasScannedInstalledApplications = true;
        ErrorMessage = null;

        try
        {
            var discoveredApplications = _applicationDiscovery.Discover();
            var addedCount = 0;
            var alreadyListedCount = 0;
            var iconFailureCount = 0;

            foreach (var discoveredApplication in discoveredApplications)
            {
                if (!TryNormalizeExecutablePath(discoveredApplication.ExecutablePath, out var path, out _))
                {
                    continue;
                }

                if (_dismissedPaths.Contains(path))
                {
                    continue;
                }

                if (_applicationsByPath.TryGetValue(path, out var existingApplication))
                {
                    existingApplication.MarkInstalled(discoveredApplication.Name);
                    alreadyListedCount++;
                    continue;
                }

                var item = AddApplication(discoveredApplication.Name, path, isInstalled: true);
                addedCount++;
                if (item.IconError is not null)
                {
                    iconFailureCount++;
                }
            }

            FilteredApplications.Refresh();
            StatusMessage = $"Detección completada: {addedCount} nuevas, {alreadyListedCount} ya estaban en la lista.";
            if (iconFailureCount > 0)
            {
                StatusMessage += $" No se pudo cargar el icono de {iconFailureCount}; se muestra un icono genérico.";
            }
        }
        catch (Exception exception) when (
            exception is UnauthorizedAccessException or SecurityException or IOException)
        {
            StatusMessage = string.Empty;
            ErrorMessage = $"No se pudieron leer las aplicaciones instaladas: {exception.Message}";
        }
    }

    private void AddExecutable()
    {
        ErrorMessage = null;
        string? selectedPath;
        try
        {
            selectedPath = _filePicker.PickExecutable();
        }
        catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
        {
            StatusMessage = string.Empty;
            ErrorMessage = $"No se pudo abrir el selector de archivos: {exception.Message}";
            return;
        }

        if (selectedPath is null)
        {
            StatusMessage = "Selección cancelada; la lista no cambió.";
            return;
        }

        if (!TryNormalizeExecutablePath(selectedPath, out var path, out var validationError))
        {
            StatusMessage = string.Empty;
            ErrorMessage = validationError;
            return;
        }

        if (_applicationsByPath.ContainsKey(path))
        {
            StatusMessage = string.Empty;
            ErrorMessage = "Ese ejecutable ya está agregado a la lista.";
            return;
        }

        var name = Path.GetFileNameWithoutExtension(path);
        _dismissedPaths.Remove(path);
        SelectedSourceFilter = SourceFilters[0];
        var item = AddApplication(name, path, isInstalled: false);
        FilteredApplications.Refresh();
        StatusMessage = item.IconError is null
            ? $"Se agregó {name}. La lista no se conserva al cerrar la aplicación."
            : $"Se agregó {name}, pero no se pudo cargar su icono: {item.IconError}";
    }

    private ApplicationItemViewModel AddApplication(
        string name,
        string executablePath,
        bool isInstalled)
    {
        var iconResult = _iconProvider.GetIcon(executablePath);
        var application = new ManagedApplication(
            Guid.NewGuid(),
            name,
            executablePath,
            IsBlockingRequested: false,
            RegisteredAt: DateTimeOffset.UtcNow);
        var item = new ApplicationItemViewModel(application, isInstalled, iconResult);

        _applicationsByPath.Add(executablePath, item);
        Applications.Add(item);
        return item;
    }

    private void RemoveApplication(object? parameter)
    {
        if (parameter is not ApplicationItemViewModel application
            || !_applicationsByPath.Remove(application.ExecutablePath))
        {
            return;
        }

        _dismissedPaths.Add(application.ExecutablePath);
        Applications.Remove(application);
        FilteredApplications.Refresh();
        StatusMessage = $"{application.Name} se quitó de la lista de esta sesión.";
    }

    private bool MatchesFilter(object item)
    {
        if (item is not ApplicationItemViewModel application)
        {
            return false;
        }

        var matchesSource = SelectedSourceFilter.Value switch
        {
            ApplicationSourceFilter.Installed => application.IsInstalled,
            ApplicationSourceFilter.ManuallyAdded => !application.IsInstalled,
            _ => true
        };
        if (!matchesSource)
        {
            return false;
        }

        return string.IsNullOrWhiteSpace(SearchText)
            || application.Name.Contains(SearchText, StringComparison.CurrentCultureIgnoreCase)
            || application.ExecutablePath.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryNormalizeExecutablePath(
        string executablePath,
        out string normalizedPath,
        out string errorMessage)
    {
        normalizedPath = string.Empty;
        errorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(executablePath))
        {
            errorMessage = "Selecciona un archivo ejecutable.";
            return false;
        }

        try
        {
            normalizedPath = Path.GetFullPath(executablePath);
        }
        catch (Exception exception) when (
            exception is ArgumentException
                or IOException
                or NotSupportedException
                or SecurityException
                or UnauthorizedAccessException)
        {
            errorMessage = $"La ruta del ejecutable no es válida: {exception.Message}";
            return false;
        }

        if (!string.Equals(Path.GetExtension(normalizedPath), ".exe", StringComparison.OrdinalIgnoreCase))
        {
            errorMessage = "El archivo seleccionado debe tener extensión .exe.";
            return false;
        }

        if (!File.Exists(normalizedPath))
        {
            errorMessage = "El archivo no existe o no se puede acceder a él.";
            return false;
        }

        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
