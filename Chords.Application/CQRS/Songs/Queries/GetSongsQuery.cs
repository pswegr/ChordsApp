using Chords.Application.DTOs;

namespace Chords.Application.CQRS.Songs.Queries;

public sealed record GetSongsQuery : IQuery<IReadOnlyList<SongListItemDto>>;