using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using NetControl.Core.Abstractions;
using NetControl.Desktop.Helpers;

namespace NetControl.Desktop.ViewModels;

public sealed class MainWindowViewModel : INotifyPropertyChanged
{
    private readonly Dictionary<NavigationSection, PageViewModel> _pages;
    private PageViewModel _currentPage;

    public MainWindowViewModel(
        IInstalledApplicationDiscovery applicationDiscovery,
        IExecutableFilePicker filePicker,
        IApplicationIconProvider iconProvider)
    {
        _pages = new Dictionary<NavigationSection, PageViewModel>
        {
            [NavigationSection.Dashboard] = new DashboardPageViewModel(),
            [NavigationSection.Applications] = new ApplicationsPageViewModel(
                applicationDiscovery,
                filePicker,
                iconProvider),
            [NavigationSection.History] = new FeaturePlaceholderPageViewModel(
                "Historial",
                "Consulta las operaciones realizadas y su resultado.",
                "↺",
                "PLANIFICADO · FASE 6",
                "El historial se habilitará junto con la persistencia SQLite en la Fase 6."),
            [NavigationSection.Settings] = new FeaturePlaceholderPageViewModel(
                "Configuración",
                "Preferencias de apariencia, inicio y notificaciones.",
                "⚙",
                "PLANIFICADO · FASE 6",
                "Las preferencias se incorporarán cuando se integre el almacenamiento local.")
        };

        NavigationItems =
        [
            new NavigationItemViewModel("Panel de control", "◫", NavigationSection.Dashboard),
            new NavigationItemViewModel("Aplicaciones", "▣", NavigationSection.Applications),
            new NavigationItemViewModel("Historial", "↺", NavigationSection.History),
            new NavigationItemViewModel("Configuración", "⚙", NavigationSection.Settings)
        ];

        NavigateCommand = new RelayCommand(
            Navigate,
            parameter => parameter is NavigationSection section && _pages.ContainsKey(section));

        _currentPage = _pages[NavigationSection.Dashboard];
        UpdateSelection(NavigationSection.Dashboard);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<NavigationItemViewModel> NavigationItems { get; }

    public ICommand NavigateCommand { get; }

    public PageViewModel CurrentPage
    {
        get => _currentPage;
        private set
        {
            if (ReferenceEquals(_currentPage, value))
            {
                return;
            }

            _currentPage = value;
            OnPropertyChanged();
        }
    }

    private void Navigate(object? parameter)
    {
        if (parameter is NavigationSection section)
        {
            CurrentPage = _pages[section];
            UpdateSelection(section);

            if (CurrentPage is ApplicationsPageViewModel applicationsPage)
            {
                applicationsPage.EnsureInstalledApplicationsLoaded();
            }
        }
    }

    private void UpdateSelection(NavigationSection section)
    {
        foreach (var item in NavigationItems)
        {
            item.IsSelected = item.Section == section;
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
