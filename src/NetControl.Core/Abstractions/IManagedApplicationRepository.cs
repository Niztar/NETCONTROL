using NetControl.Core.Models;

namespace NetControl.Core.Abstractions;

public interface IManagedApplicationRepository
{
    Task<IReadOnlyList<ManagedApplication>> GetAllAsync(
        CancellationToken cancellationToken = default);

    Task SaveAsync(
        ManagedApplication application,
        CancellationToken cancellationToken = default);

    Task DeleteAsync(
        Guid applicationId,
        CancellationToken cancellationToken = default);
}
