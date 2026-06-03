using SpecProject.Application.DTOs;

namespace SpecProject.Presentation.Validators;

public sealed class ReleaseCallUpdateValidator
{
    public IReadOnlyList<string> Validate(UpdateReleaseCallRequestDto request)
    {
        var errors = new List<string>();

        if (request.ProviderName is null && request.LifeQty is null)
        {
            errors.Add("At least one field must be informed for update.");
            return errors;
        }

        if (request.ProviderName is not null)
        {
            if (string.IsNullOrWhiteSpace(request.ProviderName))
            {
                errors.Add("ProviderName cannot be empty.");
            }
            else if (request.ProviderName.Trim().Length > 200)
            {
                errors.Add("ProviderName must have up to 200 characters.");
            }
        }

        if (request.LifeQty is not null && request.LifeQty < 0)
        {
            errors.Add("LifeQty must be greater than or equal to zero.");
        }

        return errors;
    }
}
