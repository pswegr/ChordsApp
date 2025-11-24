using Chords.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Chords.Tests.TestHelpers;

public static class DbContextFactory
{
    public static ChordsDbContext CreateInMemoryContext(string dbName)
    {
        var options = new DbContextOptionsBuilder<ChordsDbContext>()
            .UseInMemoryDatabase(databaseName: dbName)
            .Options;

        return new ChordsDbContext(options);
    }
}
