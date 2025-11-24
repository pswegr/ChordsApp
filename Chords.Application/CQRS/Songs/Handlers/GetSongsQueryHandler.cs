using Chords.Application.CQRS.Songs.Queries;
using Chords.Application.DTOs;
using Chords.Application.Interfaces;

namespace Chords.Application.CQRS.Songs.Handlers;

public sealed class GetSongsQueryHandler(ISongRepository songRepository)
        : IQueryHandler<GetSongsQuery, IReadOnlyList<SongListItemDto>>
{
    public async Task<IReadOnlyList<SongListItemDto>> Handle(
        GetSongsQuery query,
        CancellationToken cancellationToken = default)
    {
        var songs = await songRepository.GetAllAsync(cancellationToken);

        return songs
            .OrderBy(s => s.Title)
            .Select(s => new SongListItemDto(
                s.Id,
                s.Title,
                s.Artist,
                s.Key,
                s.Bpm))
            .ToList();
    }
}