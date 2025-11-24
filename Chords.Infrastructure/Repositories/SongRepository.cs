using Chords.Application.Interfaces;
using Chords.Domain.Entities;
using Chords.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chords.Infrastructure.Repositories;

public class SongRepository(ChordsDbContext context) : GenericRepository<Song>(context), ISongRepository
{
    public Task<Song?> GetSongWithDetailsAsync(int id, CancellationToken cancellationToken = default)
    {
        return _context.Songs
            .Include(s => s.Sections)
                .ThenInclude(sec => sec.Lines)
                    .ThenInclude(l => l.Chords)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }
}
