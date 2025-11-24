using Chords.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Chords.Infrastructure.Data;

public class ChordsDbContext : DbContext
{
    public ChordsDbContext(DbContextOptions<ChordsDbContext> options) : base(options) { }

    public DbSet<Song> Songs => Set<Song>();
    public DbSet<SongSection> SongSections => Set<SongSection>();
    public DbSet<SongLine> SongLines => Set<SongLine>();
    public DbSet<ChordEvent> ChordEvents => Set<ChordEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Song>(e =>
        {
            e.Property(x => x.Title).IsRequired().HasMaxLength(200);
            e.Property(x => x.Key).IsRequired().HasMaxLength(10);
        });

        modelBuilder.Entity<SongSection>()
            .HasOne(s => s.Song)
            .WithMany(x => x.Sections)
            .HasForeignKey(s => s.SongId);

        modelBuilder.Entity<SongLine>()
            .HasOne(l => l.Section)
            .WithMany(s => s.Lines)
            .HasForeignKey(l => l.SongSectionId);

        modelBuilder.Entity<ChordEvent>()
            .HasOne(c => c.Line)
            .WithMany(l => l.Chords)
            .HasForeignKey(c => c.SongLineId);
    }
}
