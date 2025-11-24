using Chords.Application.CQRS.Songs.Handlers;
using Chords.Application.CQRS.Songs.Queries;
using Chords.Application.Interfaces;
using Chords.Domain.Entities;
using Chords.Infrastructure.Repositories;
using Chords.Tests.TestHelpers;
using Microsoft.EntityFrameworkCore;

namespace Chords.Tests.Tests.Songs;

public class SongsTests
{
    [Fact]
    public async Task Handle_Returns_Ordered_List()
    {
        using var context = DbContextFactory.CreateInMemoryContext("GetSongsQueryHandlerTests");

        context.Songs.AddRange(
            new Song { Title = "B Song", Key = "C" },
            new Song { Title = "A Song", Key = "G" }
        );
        await context.SaveChangesAsync();

        ISongRepository repo = new SongRepository(context);
        var handler = new GetSongsQueryHandler(repo);

        var result = await handler.Handle(new GetSongsQuery(), CancellationToken.None);

        Assert.Equal(2, result.Count);
        Assert.Equal("A Song", result[0].Title);
        Assert.Equal("B Song", result[1].Title);
    }
}
