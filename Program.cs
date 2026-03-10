using StackExchange.Redis;

Console.WriteLine("Enter Redis connection string:");
var redisConnectionString = Console.ReadLine();

var options = ConfigurationOptions.Parse(redisConnectionString);
options.ConnectTimeout = 1000;
options.SyncTimeout = 1000;


while (true)
{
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
    
    Console.WriteLine("\nPress Esc to exit, or any other key to continue...");
    if (Console.ReadKey(true).Key == ConsoleKey.Escape)
        break;
}