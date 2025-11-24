namespace Chords.Application.DTOs;

public record SongListItemDto(
    int Id,
    string Title,
    string? Artist,
    string Key,
    int? Bpm);
