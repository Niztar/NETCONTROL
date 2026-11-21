namespace NetControl.Desktop.Helpers;

public interface IApplicationIconProvider
{
    ApplicationIconResult GetIcon(string executablePath);
}
