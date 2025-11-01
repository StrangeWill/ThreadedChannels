namespace ThreadedChannels.Data.Helpers;

public static class ConnectionStringParser
{
    public static string ParseConnectionString(string? connectionStringFromConfig)
    {
        var databaseUrl = Environment.GetEnvironmentVariable("DATABASE_URL");
        var connectionString = connectionStringFromConfig;

        if (!string.IsNullOrEmpty(databaseUrl))
        {
            // This is a bit of a funky workaround to parse the connection
            // string provided by Fly.io.
            // Use connection string provided at runtime by Fly.
            var connUrl = databaseUrl.Replace("postgres://", string.Empty);
            var pgUserPass = connUrl.Split("@")[0];
            var pgHostPortDb = connUrl.Split("@")[1];
            var pgHostPort = pgHostPortDb.Split("/")[0];
            var pgDb = pgHostPortDb.Split("/")[1].Split("?")[0];
            var pgUser = pgUserPass.Split(":")[0];
            var pgPass = pgUserPass.Split(":")[1];
            var pgHost = pgHostPort.Split(":")[0];
            var pgPort = pgHostPort.Split(":")[1];
            var updatedHost = pgHost.Replace("flycast", "internal");

            connectionString = $"Server={updatedHost};Port={pgPort};User Id={pgUser};Password={pgPass};Database={pgDb};";
        }

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("Connection string for database cannot be found.");
        }

        return connectionString;
    }
}