using System;
using System.Threading.Tasks;
using DSharpPlus;
using DotNetEnv;

namespace MyFirstBot
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {

                Env.TraversePath().Load();

                string? token = Environment.GetEnvironmentVariable("DISCORD_TOKEN");
                if (token == null) throw new NullReferenceException();

                DiscordClientBuilder builder = DiscordClientBuilder.CreateDefault(token, DiscordIntents.AllUnprivileged | DiscordIntents.MessageContents);

                builder.ConfigureEventHandlers
                (
                    b => b.HandleMessageCreated(async (s, e) =>
                    {
                        if (e.Message.Content.ToLower().StartsWith("ping"))
                        {
                            await e.Message.RespondAsync("pong!");
                        }
                    })
                );

                await builder.ConnectAsync();
                await Task.Delay(-1);
            }
            catch (NullReferenceException)
            {
                Console.Error.WriteLine("Token Is Null");
            }
        }
    }
}
