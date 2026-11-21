namespace NetControl.Core.Models;

public sealed record ManagedApplication(
    Guid Id,
    string Name,
    string ExecutablePath,
    bool IsBlockingRequested,
    DateTimeOffset RegisteredAt);
