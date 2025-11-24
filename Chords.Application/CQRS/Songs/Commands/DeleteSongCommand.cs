namespace Chords.Application.CQRS.Songs.Commands;

public sealed record DeleteSongCommand(int Id) : ICommand<bool>;
