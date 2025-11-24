using Chords.Domain.Entities;

namespace Chords.Application.Interfaces;

public interface ISongRepository : IGenericRepository<Song>
{
    Task<Song?> GetSongWithDetailsAsync(int id, CancellationToken cancellationToken = default);
}
