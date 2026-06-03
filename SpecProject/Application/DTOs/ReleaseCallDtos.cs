namespace SpecProject.Application.DTOs;

public sealed record CreateReleaseCallRequestDto(string ProviderName, int LifeQty);

public sealed record UpdateReleaseCallRequestDto(string? ProviderName, int? LifeQty);

public sealed record ReleaseCallResponseDto(
    Guid Id,
    DateTime CreateDate,
    DateTime? ModifiedDate,
    string ProviderName,
    int LifeQty);
