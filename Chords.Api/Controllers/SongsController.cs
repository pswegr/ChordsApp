using Chords.Application.CQRS;
using Chords.Application.CQRS.Songs.Commands;
using Chords.Application.CQRS.Songs.Queries;
using Chords.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace Chords.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SongsController : ControllerBase
{
    // No constructor DI – all via endpoint parameters

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SongListItemDto>>> GetSongs(
        [FromServices] IQueryHandler<GetSongsQuery, IReadOnlyList<SongListItemDto>> handler,
        CancellationToken cancellationToken)
    {
        var result = await handler.Handle(new GetSongsQuery(), cancellationToken);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<SongDto>> GetSong(
        int id,
        [FromServices] IQueryHandler<GetSongDetailsQuery, SongDto?> handler,
        CancellationToken cancellationToken)
    {
        var dto = await handler.Handle(new GetSongDetailsQuery(id), cancellationToken);
        if (dto is null) return NotFound();
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<object>> CreateSong(
        [FromBody] UpsertSongDto request,
        [FromServices] ICommandHandler<CreateSongCommand, int> handler,
        CancellationToken cancellationToken)
    {
        var id = await handler.Handle(new CreateSongCommand(request), cancellationToken);
        return CreatedAtAction(nameof(GetSong), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateSong(
        int id,
        [FromBody] UpsertSongDto request,
        [FromServices] ICommandHandler<UpdateSongCommand, bool> handler,
        CancellationToken cancellationToken)
    {
        var success = await handler.Handle(new UpdateSongCommand(id, request), cancellationToken);
        if (!success) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteSong(
        int id,
        [FromServices] ICommandHandler<DeleteSongCommand, bool> handler,
        CancellationToken cancellationToken)
    {
        var success = await handler.Handle(new DeleteSongCommand(id), cancellationToken);
        if (!success) return NotFound();
        return NoContent();
    }
}
