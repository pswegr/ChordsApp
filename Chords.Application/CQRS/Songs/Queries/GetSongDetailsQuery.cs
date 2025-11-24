using Chords.Application.DTOs;

namespace Chords.Application.CQRS.Songs.Queries;

public sealed record GetSongDetailsQuery(int Id) : IQuery<SongDto?>;
