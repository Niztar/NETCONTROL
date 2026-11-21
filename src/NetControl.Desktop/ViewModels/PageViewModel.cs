namespace NetControl.Desktop.ViewModels;

public abstract class PageViewModel(string title, string subtitle)
{
    public string Title { get; } = title;

    public string Subtitle { get; } = subtitle;
}
