using NetControl.Core.Models;

namespace NetControl.Core.Abstractions;

public interface IFirewallController
{
    Task<FirewallApplicationState> GetStateAsync(
        ManagedApplication application,
        CancellationToken cancellationToken = default);

    Task<FirewallOperationResult> SetBlockedAsync(
        ManagedApplication application,
        bool blocked,
        CancellationToken cancellationToken = default);

    Task<FirewallOperationResult> RemoveManagedRulesAsync(
        ManagedApplication application,
        CancellationToken cancellationToken = default);
}
