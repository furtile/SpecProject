using SpecProject.Domain;

namespace SpecProject.Application.Interfaces;

public interface IReleaseCallRepository
{
    Task AddAsync(ReleaseCall releaseCall, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<ReleaseCall>> ListAsync(CancellationToken cancellationToken = default);
    Task<ReleaseCall?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task UpdateAsync(ReleaseCall releaseCall, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
