using System;
using System.Collections.Generic;
using System.Text;

namespace Chords.Domain.Entities;

public class Song
{
    public int Id { get; set; }
    public string Title { get; set; } = default!;
    public string? Artist { get; set; }
    public string Key { get; set; } = "C";
    public int? Bpm { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<SongSection> Sections { get; set; } = new List<SongSection>();
}

public class SongSection
{
    public int Id { get; set; }
    public int SongId { get; set; }
    public string Name { get; set; } = default!;
    public int Order { get; set; }

    public Song Song { get; set; } = default!;
    public ICollection<SongLine> Lines { get; set; } = new List<SongLine>();
}

public class SongLine
{
    public int Id { get; set; }
    public int SongSectionId { get; set; }
    public string Lyrics { get; set; } = string.Empty;
    public int Order { get; set; }

    public SongSection Section { get; set; } = default!;
    public ICollection<ChordEvent> Chords { get; set; } = new List<ChordEvent>();
}

public class ChordEvent
{
    public int Id { get; set; }
    public int SongLineId { get; set; }
    public string Chord { get; set; } = default!;
    public int CharacterIndex { get; set; }

    public SongLine Line { get; set; } = default!;
}
