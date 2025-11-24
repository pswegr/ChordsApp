namespace Chords.Application.DTOs;

public record ChordEventDto(int Id, string Chord, int CharacterIndex);
public record SongLineDto(int Id, string Lyrics, int Order, List<ChordEventDto> Chords);
public record SongSectionDto(int Id, string Name, int Order, List<SongLineDto> Lines);

public record SongDto(
    int Id,
    string Title,
    string? Artist,
    string Key,
    int? Bpm,
    List<SongSectionDto> Sections);

public record UpsertChordEventDto(string Chord, int CharacterIndex);
public record UpsertSongLineDto(string Lyrics, int Order, List<UpsertChordEventDto> Chords);
public record UpsertSongSectionDto(string Name, int Order, List<UpsertSongLineDto> Lines);

public record UpsertSongDto(
    string Title,
    string? Artist,
    string Key,
    int? Bpm,
    List<UpsertSongSectionDto> Sections);
