using Npgsql;

namespace Cafebee.Api.Data;

public enum DatabaseProvider
{
    Sqlite,
    Postgres
}

/// <summary>
/// Works out which database a connection string points to.
/// Accepts the "postgresql://user:pass@host/db?sslmode=require" URLs that Neon and Render give you,
/// and turns them into the "Host=…;Username=…" format Npgsql expects.
/// </summary>
public static class DatabaseConnection
{
    public static (DatabaseProvider Provider, string ConnectionString) Resolve(string connectionString)
    {
        var value = connectionString.Trim();

        if (value.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
            return (DatabaseProvider.Postgres, FromUrl(value));

        if (value.Contains("Host=", StringComparison.OrdinalIgnoreCase))
            return (DatabaseProvider.Postgres, value);

        return (DatabaseProvider.Sqlite, value);
    }

    private static string FromUrl(string url)
    {
        var uri = new Uri(url);
        var credentials = uri.UserInfo.Split(':', 2);

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.IsDefaultPort || uri.Port <= 0 ? 5432 : uri.Port,
            Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
            Username = Uri.UnescapeDataString(credentials[0]),
            Password = credentials.Length > 1 ? Uri.UnescapeDataString(credentials[1]) : null,
            SslMode = SslMode.Require
        };

        foreach (var pair in uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var parts = pair.Split('=', 2);
            var key = Uri.UnescapeDataString(parts[0]).ToLowerInvariant();
            var val = parts.Length > 1 ? Uri.UnescapeDataString(parts[1]) : string.Empty;

            switch (key)
            {
                case "sslmode" when Enum.TryParse<SslMode>(val.Replace("-", ""), ignoreCase: true, out var ssl):
                    builder.SslMode = ssl;
                    break;
                case "channel_binding" when Enum.TryParse<ChannelBinding>(val, ignoreCase: true, out var binding):
                    builder.ChannelBinding = binding;
                    break;
            }
        }

        return builder.ConnectionString;
    }
}
