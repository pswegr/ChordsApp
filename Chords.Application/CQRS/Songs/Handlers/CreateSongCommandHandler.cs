using Chords.Application.CQRS.Songs.Commands;
using Chords.Application.DTOs;
using Chords.Application.Interfaces;
using Chords.Domain.Entities;

namespace Chords.Application.CQRS.Songs.Handlers;

public sealed class CreateSongCommandHandler(ISongRepository songRepository)
        : ICommandHandler<CreateSongCommand, int>
{
    public async Task<int> Handle(
        CreateSongCommand command,
        CancellationToken cancellationToken = default)
    {
        var song = MapFromUpsert(command.Song);

        await songRepository.AddAsync(song, cancellationToken);
        await songRepository.SaveChangesAsync(cancellationToken);

        return song.Id;
    }

    private static Song MapFromUpsert(UpsertSongDto request)
    {
        var song = new Song
        {
            Title = request.Title,
            Artist = request.Artist,
            Key = request.Key,
            Bpm = request.Bpm
        };

        foreach (var secDto in request.Sections.OrderBy(s => s.Order))
        {
            var sec = new SongSection
            {
                Name = secDto.Name,
                Order = secDto.Order
            };

            foreach (var lineDto in secDto.Lines.OrderBy(l => l.Order))
            {
                var line = new SongLine
                {
                    Lyrics = lineDto.Lyrics,
                    Order = lineDto.Order
                };

                foreach (var chordDto in lineDto.Chords)
                {
                    line.Chords.Add(new ChordEvent
                    {
                        Chord = chordDto.Chord,
                        CharacterIndex = chordDto.CharacterIndex
                    });
                }

                sec.Lines.Add(line);
            }

            song.Sections.Add(sec);
        }

        return song;
    }
}