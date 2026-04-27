using Microsoft.AspNetCore.Mvc;
using RickAndMorty.Bff.Api.Application.Services;

namespace RickAndMorty.Bff.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public sealed class EpisodesController(IRickAndMortyService service) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(EpisodeResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEpisodes([FromQuery] int page = 1, [FromQuery] string? name = null, CancellationToken cancellationToken = default)
    {
        var result = await service.GetEpisodesAsync(page, name, cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}/details")]
    [ProducesResponseType(typeof(EpisodeDetailsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEpisodeDetails(int id, CancellationToken cancellationToken = default)
    {
        var result = await service.GetEpisodeDetailsAsync(id, cancellationToken);
        return result != null ? Ok(result) : NotFound();
    }

    [HttpGet("location/{id:int}")]
    [ProducesResponseType(typeof(LocationDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLocationDetails(int id, CancellationToken cancellationToken = default)
    {
        var result = await service.GetLocationAsync(id, cancellationToken);
        return result != null ? Ok(result) : NotFound();
    }
}
