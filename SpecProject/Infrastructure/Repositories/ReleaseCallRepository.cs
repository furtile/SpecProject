using Microsoft.EntityFrameworkCore;
using SpecProject.Application.Interfaces;
using SpecProject.Domain;
using SpecProject.Infrastructure.Data;

namespace SpecProject.Infrastructure.Repositories;

public sealed class ReleaseCallRepository(AppDbContext dbContext) : IReleaseCallRepository
{
    public async Task AddAsync(ReleaseCall releaseCall, CancellationToken cancellationToken = default)
    {
        await dbContext.ReleaseCalls.AddAsync(releaseCall, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ReleaseCall>> ListAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.ReleaseCalls
            .AsNoTracking()
            .OrderByDescending(x => x.CreateDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<ReleaseCall?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await dbContext.ReleaseCalls.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task UpdateAsync(ReleaseCall releaseCall, CancellationToken cancellationToken = default)
    {
        dbContext.ReleaseCalls.Update(releaseCall);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var releaseCall = await dbContext.ReleaseCalls.FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        if (releaseCall is null)
        {
            return false;
        }

        dbContext.ReleaseCalls.Remove(releaseCall);
        await dbContext.SaveChangesAsync(cancellationToken);
        return true;
    }
}
