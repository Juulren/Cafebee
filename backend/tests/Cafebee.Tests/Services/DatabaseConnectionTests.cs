using Cafebee.Api.Data;
using Npgsql;

namespace Cafebee.Tests.Services;

public class DatabaseConnectionTests
{
    [Fact]
    public void SqliteConnectionString_StaysSqlite()
    {
        var (provider, cs) = DatabaseConnection.Resolve("Data Source=cafebee.db");

        Assert.Equal(DatabaseProvider.Sqlite, provider);
        Assert.Equal("Data Source=cafebee.db", cs);
    }

    [Fact]
    public void NeonUrl_IsConvertedForNpgsql()
    {
        var (provider, cs) = DatabaseConnection.Resolve(
            "postgresql://cafe_owner:p%40ss@ep-cool-bee-123.us-east-2.aws.neon.tech/neondb?sslmode=require&channel_binding=require");

        Assert.Equal(DatabaseProvider.Postgres, provider);
        var parsed = new NpgsqlConnectionStringBuilder(cs);
        Assert.Equal("ep-cool-bee-123.us-east-2.aws.neon.tech", parsed.Host);
        Assert.Equal(5432, parsed.Port);
        Assert.Equal("neondb", parsed.Database);
        Assert.Equal("cafe_owner", parsed.Username);
        Assert.Equal("p@ss", parsed.Password);
        Assert.Equal(SslMode.Require, parsed.SslMode);
        Assert.Equal(ChannelBinding.Require, parsed.ChannelBinding);
    }

    [Fact]
    public void KeywordPostgresConnectionString_IsPostgres()
    {
        var (provider, _) = DatabaseConnection.Resolve("Host=localhost;Database=cafebee;Username=postgres;Password=x");

        Assert.Equal(DatabaseProvider.Postgres, provider);
    }
}
