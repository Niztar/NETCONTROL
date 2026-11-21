using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace NetControl.Desktop.ViewModels;

public sealed class NavigationItemViewModel : INotifyPropertyChanged
{
    private bool _isSelected;

    public NavigationItemViewModel(string title, string symbol, NavigationSection section)
    {
        Title = title;
        Symbol = symbol;
        Section = section;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Title { get; }

    public string Symbol { get; }

    public NavigationSection Section { get; }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected == value)
            {
                return;
            }

            _isSelected = value;
            OnPropertyChanged();
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
