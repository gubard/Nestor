namespace Nestor.Db.Models;

public sealed class MigrationEntity
{
    public string Id { get; set; } = string.Empty;
    public string Sql { get; set; } = string.Empty;
}
