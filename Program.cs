using DSharpPlus;
using DSharpPlus.Entities;
using DSharpPlus.Commands;
using DotNetEnv;
using DSharpPlus.Commands.Processors.TextCommands;
using DSharpPlus.Commands.Processors.TextCommands.Parsing;

namespace DiscordBot
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                Env.TraversePath().Load();

                string? discordToken = Environment.GetEnvironmentVariable("DISCORD_TOKEN");
                if (string.IsNullOrWhiteSpace(discordToken)) throw new NullReferenceException();

                DiscordClientBuilder builder = DiscordClientBuilder.CreateDefault(discordToken, DiscordIntents.AllUnprivileged | DiscordIntents.MessageContents);
                builder.UseCommands((IServiceProvider serviceProvider, CommandsExtension extension) =>
                {
                    extension.AddCommands([typeof(Commands)]);

                    TextCommandProcessor textCommandProcessor = new(new()
                    {
                        PrefixResolver = new DefaultPrefixResolver(true, "!", "?", "&").ResolvePrefixAsync,
                    });
                    extension.AddProcessor(textCommandProcessor);
                });

                DiscordClient client = builder.Build();
            
                // We can specify a status for our bot. Let's set it to "playing" and set the activity to "with fire".
                DiscordActivity status = new(GetRandomStatus(), DiscordActivityType.Playing);

                // Now we connect and log in.
                await client.ConnectAsync(status, DiscordUserStatus.DoNotDisturb);
                await Task.Delay(-1);

                Console.WriteLine("Discord Bot Is Now Connected");
            }
            catch (NullReferenceException)
            {
                Console.WriteLine("Error: Discord Token Not Found");
                Environment.Exit(1);
            }
        }

        private static string GetRandomStatus()
        {
            List<string> statuses = new List<string>()
            {
                "Playing Pickle Clicker",
                "Playing osu!",
                "Eating peanut noodles",
                "Finding the One Piece",
                "Currently inside your walls",
                "Watching Anime"
            };
            Random random = new Random();
            int randomIndex = random.Next(0, statuses.Count - 1);
            return statuses[randomIndex];
        }
    }
}
