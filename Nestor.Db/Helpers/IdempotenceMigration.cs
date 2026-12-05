using System.Collections.Frozen;
using System.Collections.Generic;
using Nestor.Db.Models;

namespace Nestor.Db.Helpers;

public static class IdempotenceMigration
{
    public static readonly FrozenDictionary<string, SqlQuery> Migrations;

    static IdempotenceMigration()
    {
        Migrations = new Dictionary<string, SqlQuery>
        {
            {
                "0000_00_00_01_01",
                @"
CREATE TABLE IF NOT EXISTS Idempotents (
  Id        TEXT    NOT NULL PRIMARY KEY,
  Data      BLOB    NOT NULL,
  DataType  TEXT    NOT NULL,
  CreatedAt TEXT    NOT NULL DEFAULT (strftime('%Y-%m-%dT%H:%M:%fZ','now'))
);
"
            },
        }.ToFrozenDictionary();
    }
}
