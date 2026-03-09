using StackExchange.Redis;

Console.WriteLine("Enter Redis connection string:");
var redisConnectionString = Console.ReadLine();

var options = ConfigurationOptions.Parse(redisConnectionString);
options.SyncTimeout = 1000;

using (var connection = ConnectionMultiplexer.Connect(options))
{
    var cache = connection.GetDatabase();
    var key = "keyName";

    var value = cache.StringGet(key);
    Console.WriteLine($"{key} BEFORE set: {value}");

    var result = cache.StringSet(key, "value");

    value = cache.StringGet(key);
    Console.WriteLine($"{key} AFTER set: {value}");
}