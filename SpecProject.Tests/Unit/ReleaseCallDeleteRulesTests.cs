using Microsoft.Extensions.Logging.Abstractions;
using SpecProject.Application.Interfaces;
using SpecProject.Application.Services;
using SpecProject.Domain;

namespace SpecProject.Tests.Unit;

public sealed class ReleaseCallDeleteRulesTests
{
    [Fact]
    public async Task Delete_ShouldReturnFalse_WhenIdDoesNotExist()
    {
        var repository = new FakeRepository();
        var service = new ReleaseCallService(repository, NullLogger<ReleaseCallService>.Instance);

        var deleted = await service.DeleteAsync(Guid.NewGuid());

        Assert.False(deleted);
    }

    private sealed class FakeRepository : IReleaseCallRepository
    {
        public Task AddAsync(ReleaseCall releaseCall, CancellationToken cancellationToken = default) => Task.CompletedTask;

        public Task<IReadOnlyList<ReleaseCall>> ListAsync(CancellationToken cancellationToken = default)
            => Task.FromResult<IReadOnlyList<ReleaseCall>>(new List<ReleaseCall>());

        public Task<ReleaseCall?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult<ReleaseCall?>(null);

        public Task UpdateAsync(ReleaseCall releaseCall, CancellationToken cancellationToken = default)
            => Task.CompletedTask;

        public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
            => Task.FromResult(false);
    }
}
