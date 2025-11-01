using ThreadedChannels.Data.Helpers;

namespace ThreadedChannels.Tests.ThreadedChannels.Data.Helpers;

public class ConnectionStringParserTests
{
    private const string expectedString = "Server=threadedchannels.internal;Port=5432;User Id=threadedchannels;Password=spaghetti;Database=threadedchannels;";

    [Test]
    public void ParseConnectionStringTest()
    {
        var configString = "Host=localhost; Database=Derp; Username=foo; Password=bar";

        // Should pull from the environment and build the `expectedString`
        Environment.SetEnvironmentVariable(
            "DATABASE_URL",
            "postgres://threadedchannels:spaghetti@threadedchannels.flycast:5432/threadedchannels?sslmode=disable");
        var result = ConnectionStringParser.ParseConnectionString(configString);
        Assert.That(result, Is.EqualTo(expectedString));

        // Should use the config string
        Environment.SetEnvironmentVariable("DATABASE_URL", null);
        result = ConnectionStringParser.ParseConnectionString(configString);
        Assert.That(result, Is.EqualTo(configString));

        // Shouldn't break when there's no query string at the end
        Environment.SetEnvironmentVariable(
            "DATABASE_URL",
            "postgres://threadedchannels:spaghetti@threadedchannels.flycast:5432/threadedchannels");
        result = ConnectionStringParser.ParseConnectionString(configString);
        Assert.That(result, Is.EqualTo(expectedString));
    }
}