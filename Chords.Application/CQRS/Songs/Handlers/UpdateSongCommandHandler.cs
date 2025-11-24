using Chords.Application.CQRS.Songs.Commands;
using Chords.Application.Interfaces;
using Chords.Domain.Entities;

namespace Chords.Application.CQRS.Songs.Handlers;

public sealed class UpdateSongCommandHandler(ISongRepository songRepository)
        : ICommandHandler<UpdateSongCommand, bool>
{
    public async Task<bool> Handle(
        UpdateSongCommand command,
        CancellationToken cancellationToken = default)
    {
        var song = await songRepository.GetSongWithDetailsAsync(command.Id, cancellationToken);
        if (song is null) return false;

        var dto = command.Song;

        // update basic info
        song.Title = dto.Title;
        song.Artist = dto.Artist;
        song.Key = dto.Key;
        song.Bpm = dto.Bpm;
        song.UpdatedAt = DateTime.UtcNow;

        // rebuild children
        foreach (var section in song.Sections.ToList())
        {
            foreach (var line in section.Lines.ToList())
            {
                line.Chords.Clear();
            }
            section.Lines.Clear();
        }
        song.Sections.Clear();

        foreach (var secDto in dto.Sections)
        {
            var sec = new SongSection
            {
                Name = secDto.Name,
                Order = secDto.Order
            };

            foreach (var lineDto in secDto.Lines)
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

        songRepository.Update(song);
        await songRepository.SaveChangesAsync(cancellationToken);

        return true;
    }
}
