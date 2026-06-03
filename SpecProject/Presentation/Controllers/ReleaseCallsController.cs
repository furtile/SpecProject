using Microsoft.AspNetCore.Mvc;
using SpecProject.Application.DTOs;
using SpecProject.Application.Services;
using SpecProject.Presentation.Errors;
using SpecProject.Presentation.Validators;

namespace SpecProject.Presentation.Controllers;

[ApiController]
[Route("api/releasecalls")]
public sealed class ReleaseCallsController(
    ReleaseCallService service,
    ReleaseCallCreateValidator createValidator,
    ReleaseCallUpdateValidator updateValidator) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateReleaseCallRequestDto request, CancellationToken cancellationToken)
    {
        var errors = createValidator.Validate(request);
        if (errors.Count > 0)
        {
            return ApiErrorResponses.BadRequest(errors);
        }

        var created = await service.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken)
    {
        var items = await service.ListAsync(cancellationToken);
        return Ok(items);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await service.GetByIdAsync(id, cancellationToken);
        return item is null
            ? ApiErrorResponses.NotFound($"ReleaseCall '{id}' was not found.")
            : Ok(item);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateReleaseCallRequestDto request, CancellationToken cancellationToken)
    {
        var errors = updateValidator.Validate(request);
        if (errors.Count > 0)
        {
            return ApiErrorResponses.BadRequest(errors);
        }

        try
        {
            var updated = await service.UpdateAsync(id, request, cancellationToken);
            return updated is null
                ? ApiErrorResponses.NotFound($"ReleaseCall '{id}' was not found.")
                : Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return ApiErrorResponses.BadRequest(new[] { ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await service.DeleteAsync(id, cancellationToken);
        return deleted
            ? NoContent()
            : ApiErrorResponses.NotFound($"ReleaseCall '{id}' was not found.");
    }
}
