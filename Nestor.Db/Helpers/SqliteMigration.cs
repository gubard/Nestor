using System.Collections.Frozen;
using System.Collections.Generic;
using Nestor.Db.Models;

namespace Nestor.Db.Helpers;

public static class SqliteMigration
{
    public static readonly FrozenDictionary<string, SqlQuery> Migrations;

    static SqliteMigration()
    {
        Migrations = new Dictionary<string, SqlQuery>
        {
            {
                "0000_00_00_00_01",
                @"
DROP TABLE IF EXISTS Migrations;
CREATE TABLE IF NOT EXISTS Migrations (
    Id TEXT PRIMARY KEY NOT NULL,
    Sql TEXT NOT NULL
);"
            },
            {
                "0000_00_00_00_02",
                @"
CREATE TABLE IF NOT EXISTS Events (
    Id INTEGER PRIMARY KEY AUTOINCREMENT NOT NULL,
    EntityId TEXT NOT NULL,
    EntityType TEXT NOT NULL CHECK(length(EntityType) <= 255),
    EntityProperty TEXT NOT NULL CHECK(length(EntityProperty) <= 255),
    UserId TEXT NOT NULL CHECK(length(UserId) <= 255),
    CreatedAt TEXT NOT NULL,
    EntityBooleanValue INTEGER CHECK (EntityBooleanValue IN (0, 1)),
    EntityByteValue INTEGER,
    EntityUInt16Value INTEGER,
    EntityUInt32Value INTEGER,
    EntityUInt64Value INTEGER,
    EntitySByteValue INTEGER,
    EntityInt16Value INTEGER,
    EntityInt32Value INTEGER,
    EntityInt64Value INTEGER,
    EntitySingleValue REAL,
    EntityDoubleValue REAL,
    EntityDecimalValue TEXT,
    EntityCharValue TEXT CHECK(length(EntityCharValue) <= 1),
    EntityByteArrayValue BLOB,
    EntityStringValue TEXT,
    EntityGuidValue TEXT,
    EntityDateTimeValue TEXT,
    EntityDateTimeOffsetValue TEXT,
    EntityDateOnlyValue TEXT,
    EntityTimeOnlyValue TEXT,
    EntityTimeSpanValue TEXT,
    TransactionId TEXT NOT NULL
);
"
            },
            {
                "0000_00_00_00_03",
                @"
CREATE TABLE IF NOT EXISTS Objects (
    Key TEXT PRIMARY KEY NOT NULL,
    Content BLOB NOT NULL,
    ContentType TEXT NOT NULL
);
"
            },
        }.ToFrozenDictionary();
    }
}
