using SpecProject.Application.DTOs;
using SpecProject.Application.Interfaces;
using SpecProject.Domain;

namespace SpecProject.Application.Services;

public sealed class ReleaseCallService(IReleaseCallRepository repository, ILogger<ReleaseCallService> logger)
{
    public async Task<ReleaseCallResponseDto> CreateAsync(CreateReleaseCallRequestDto request, CancellationToken cancellationToken = default)
    {
        var releaseCall = ReleaseCall.Create(request.ProviderName, request.LifeQty);
        await repository.AddAsync(releaseCall, cancellationToken);

        logger.LogInformation("Created ReleaseCall {ReleaseCallId} for provider {ProviderName}", releaseCall.Id, releaseCall.ProviderName);

        return ToResponse(releaseCall);
    }

    public async Task<IReadOnlyList<ReleaseCallResponseDto>> ListAsync(CancellationToken cancellationToken = default)
    {
        var releaseCalls = await repository.ListAsync(cancellationToken);
        logger.LogInformation("Listed {Count} ReleaseCalls", releaseCalls.Count);

        return releaseCalls.Select(ToResponse).ToList();
    }

    public async Task<ReleaseCallResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var releaseCall = await repository.GetByIdAsync(id, cancellationToken);
        if (releaseCall is null)
        {
            logger.LogInformation("ReleaseCall {ReleaseCallId} not found", id);
            return null;
        }

        return ToResponse(releaseCall);
    }

    public async Task<ReleaseCallResponseDto?> UpdateAsync(Guid id, UpdateReleaseCallRequestDto request, CancellationToken cancellationToken = default)
    {
        var releaseCall = await repository.GetByIdAsync(id, cancellationToken);
        if (releaseCall is null)
        {
            logger.LogInformation("Update failed because ReleaseCall {ReleaseCallId} was not found", id);
            return null;
        }

        releaseCall.Update(request.ProviderName, request.LifeQty);
        await repository.UpdateAsync(releaseCall, cancellationToken);

        logger.LogInformation("Updated ReleaseCall {ReleaseCallId}", id);
        return ToResponse(releaseCall);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var deleted = await repository.DeleteAsync(id, cancellationToken);
        if (deleted)
        {
            logger.LogInformation("Deleted ReleaseCall {ReleaseCallId}", id);
        }
        else
        {
            logger.LogInformation("Delete ignored because ReleaseCall {ReleaseCallId} was not found", id);
        }

        return deleted;
    }

    private static ReleaseCallResponseDto ToResponse(ReleaseCall releaseCall)
    {
        return new ReleaseCallResponseDto(
            releaseCall.Id,
            releaseCall.CreateDate,
            releaseCall.ModifiedDate,
            releaseCall.ProviderName,
            releaseCall.LifeQty);
    }
}
