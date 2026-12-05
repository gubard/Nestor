using System;
using Nestor.Db.Models;

namespace Nestor.Db.Exceptions;

public sealed class SqlException : Exception
{
    public SqlException(string connectionString, SqlQuery query, Exception inner)
        : base(
            $"{inner.Message}{Environment.NewLine}{query.Sql}{Environment.NewLine}{connectionString}",
            inner
        )
    {
        Query = query;
        ConnectionString = connectionString;
    }

    public SqlQuery Query { get; }
    public string ConnectionString { get; }
}
