using System.Runtime.CompilerServices;
using Gaia.Services;
using Nestor.Db.Helpers;
using Nestor.Db.Models;
using Nestor.Db.Services;

namespace Nestor.Db.Sqlite.Services;

public sealed class AdoDbIdempotenceService : IIdempotenceService
{
    public AdoDbIdempotenceService(IAdoDatabaseFactory factory, ISerializer serializer)
    {
        _factory = factory;
        _serializer = serializer;
    }

    public ConfiguredValueTaskAwaitable<T?> GetAsync<T>(Guid id, CancellationToken ct)
        where T : class
    {
        return GetCore<T>(id, ct).ConfigureAwait(false);
    }

    public ConfiguredValueTaskAwaitable AddAsync(Guid id, object value, CancellationToken ct)
    {
        return AddCore(id, value, ct).ConfigureAwait(false);
    }

    private readonly IAdoDatabaseFactory _factory;
    private readonly ISerializer _serializer;

    private async ValueTask AddCore(Guid id, object value, CancellationToken ct)
    {
        var database = await _factory.CreateAsync(ct);
        await using var stream = new MemoryStream();
        await _serializer.SerializeAsync(stream, value, ct);
        stream.Position = 0;

        var item = new IdempotentEntity
        {
            Data = stream.ToArray(),
            CreatedAt = DateTimeOffset.UtcNow,
            DataType = _serializer.FileExtension,
            Id = id,
        };

        await database.ExecuteAsync(
            async command =>
            {
                IdempotentEntity[] items = [item];
                await command.ExecuteNonQueryAsync(items.CreateInsertQuery(), ct);
            },
            ct
        );
    }

    private async ValueTask<T?> GetCore<T>(Guid id, CancellationToken ct)
        where T : class
    {
        var database = await _factory.CreateAsync(ct);

        var item = await database.ExecuteAsync(
            command => command.GetIdempotentsByIdAsync(id, ct),
            ct
        );

        if (item is null)
        {
            return null;
        }

        await using var stream = new MemoryStream(item.Data);
        stream.Position = 0;

        return await _serializer.DeserializeAsync<T>(stream, ct);
    }
}
