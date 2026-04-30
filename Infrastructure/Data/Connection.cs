using System;
using Npgsql;

namespace Infrastructure.Data;

public class Connection
{
    private const string connectionString = "Host=localhost;Database=instagram;Username=postgres;Password=12345";
    public NpgsqlConnection ConnectionText()
    {
        return new NpgsqlConnection(connectionString);
    }
}
