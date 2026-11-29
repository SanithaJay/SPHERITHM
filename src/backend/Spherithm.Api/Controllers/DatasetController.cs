
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Spherithm.Application.Datasets.Commands;

namespace Spherithm.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/datasets")]
public sealed class DatasetController : ControllerBase
{
    private readonly RegisterDatasetHandler _handler;

    public DatasetController(RegisterDatasetHandler handler)
    {
        _handler = handler;
    }

    [HttpPost]
    public async Task<IActionResult> Register(
        [FromBody] RegisterDatasetRequest request,
        CancellationToken cancellationToken)
    {
        var ownerClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!Guid.TryParse(ownerClaim, out var ownerId) ||
            ownerId == Guid.Empty)
        {
            return Unauthorized(new
            {
                Error = "A valid authenticated user identity is required."
            });
        }

        var command = new RegisterDatasetCommand(
            request.Name,
            request.Description,
            ownerId);

        var datasetId = await _handler.HandleAsync(
            command,
            cancellationToken);

        return Created(
            $"/api/datasets/{datasetId}",
            new
            {
                Id = datasetId,
                request.Name,
                request.Description,
                OwnerId = ownerId
            });
    }
}

public sealed class RegisterDatasetRequest
{
    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; init; }
}
