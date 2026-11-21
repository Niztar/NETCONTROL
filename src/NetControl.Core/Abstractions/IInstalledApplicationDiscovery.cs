using NetControl.Core.Models;

namespace NetControl.Core.Abstractions;

public interface IInstalledApplicationDiscovery
{
    IReadOnlyList<DiscoveredApplication> Discover();
}
