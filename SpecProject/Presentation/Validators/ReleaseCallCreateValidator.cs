using SpecProject.Application.DTOs;

namespace SpecProject.Presentation.Validators;

public sealed class ReleaseCallCreateValidator
{
    public IReadOnlyList<string> Validate(CreateReleaseCallRequestDto request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.ProviderName))
        {
            errors.Add("ProviderName is required.");
        }
        else if (request.ProviderName.Trim().Length > 200)
        {
            errors.Add("ProviderName must have up to 200 characters.");
        }

        if (request.LifeQty < 0)
        {
            errors.Add("LifeQty must be greater than or equal to zero.");
        }

        return errors;
    }
}
