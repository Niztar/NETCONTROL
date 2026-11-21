namespace NetControl.Core.Models;

public sealed record FirewallOperationResult(
    bool Succeeded,
    FirewallApplicationState ObservedState,
    string? ErrorMessage);
