using Chords.Application.CQRS.Songs.Commands;
using Chords.Application.Interfaces;

namespace Chords.Application.CQRS.Songs.Handlers;

public sealed class DeleteSongCommandHandler(ISongRepository songRepository)
        : ICommandHandler<DeleteSongCommand, bool>
{
    public async Task<bool> Handle(
        DeleteSongCommand command,
        CancellationToken cancellationToken = default)
    {
        var song = await songRepository.GetByIdAsync(command.Id, cancellationToken);
        if (song is null) return false;

        songRepository.Remove(song);
        await songRepository.SaveChangesAsync(cancellationToken);
        return true;
    }
}
