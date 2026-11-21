namespace NetControl.Desktop.ViewModels;

public sealed class FeaturePlaceholderPageViewModel : PageViewModel
{
    public FeaturePlaceholderPageViewModel(
        string title,
        string subtitle,
        string symbol,
        string availabilityStage,
        string availabilityMessage)
        : base(title, subtitle)
    {
        Symbol = symbol;
        AvailabilityStage = availabilityStage;
        AvailabilityMessage = availabilityMessage;
    }

    public string Symbol { get; }

    public string AvailabilityStage { get; }

    public string AvailabilityMessage { get; }

    public string StatusHeading => "Este módulo aún no está operativo";
}
