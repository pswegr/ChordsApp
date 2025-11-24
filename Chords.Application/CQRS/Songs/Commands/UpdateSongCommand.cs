using Chords.Application.DTOs;

namespace Chords.Application.CQRS.Songs.Commands;

public sealed record UpdateSongCommand(int Id, UpsertSongDto Song) : ICommand<bool>;
