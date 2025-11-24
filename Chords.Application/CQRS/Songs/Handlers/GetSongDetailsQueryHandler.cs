using Chords.Application.CQRS.Songs.Queries;
using Chords.Application.DTOs;
using Chords.Application.Interfaces;

namespace Chords.Application.CQRS.Songs.Handlers;

public sealed class GetSongDetailsQueryHandler(ISongRepository songRepository)
        : IQueryHandler<GetSongDetailsQuery, SongDto?>
{
    public async Task<SongDto?> Handle(
        GetSongDetailsQuery query,
        CancellationToken cancellationToken = default)
    {
        var song = await songRepository.GetSongWithDetailsAsync(query.Id, cancellationToken);
        if (song is null) return null;

        return new SongDto(
            song.Id,
            song.Title,
            song.Artist,
            song.Key,
            song.Bpm,
            song.Sections
                .OrderBy(sec => sec.Order)
                .Select(sec => new SongSectionDto(
                    sec.Id,
                    sec.Name,
                    sec.Order,
                    sec.Lines
                        .OrderBy(l => l.Order)
                        .Select(l => new SongLineDto(
                            l.Id,
                            l.Lyrics,
                            l.Order,
                            l.Chords
                                .OrderBy(c => c.CharacterIndex)
                                .Select(c => new ChordEventDto(c.Id, c.Chord, c.CharacterIndex))
                                .ToList()))
                        .ToList()))
                .ToList());
    }
}
