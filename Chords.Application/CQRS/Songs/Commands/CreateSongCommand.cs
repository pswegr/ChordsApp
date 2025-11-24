using Chords.Application.DTOs;

namespace Chords.Application.CQRS.Songs.Commands;

public sealed record CreateSongCommand(UpsertSongDto Song) : ICommand<int>;
