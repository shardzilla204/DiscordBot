using System;
using System.Threading.Tasks;
using DSharpPlus;
using DotNetEnv;

namespace DiscordBot
{
    class Program
    {
        private static string _prefix = "!";
        private static string[] _commands = ["suit", "collect"];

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
                    eventBuilder => eventBuilder.HandleMessageCreated(async (discordClient, eventArgs) =>
                    {
                        string messageContent = eventArgs.Message.Content.ToLower();
                        if (!HasPrefix(messageContent))
                        {
                            Console.Error.WriteLine($"Message Doesn't Have Prefix ({_prefix})");
                            return;
                        }

                        string command = messageContent.Replace("!", "");
                        if (!HasCommand(command))
                        {
                            Console.Error.WriteLine($"Command ({command}) Does Not Exist");
                            return;
                        }

                        if (command.StartsWith("suit"))
                        {
                            await eventArgs.Message.RespondAsync("suit time");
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

        private static bool HasPrefix(string messageContent)
        {
            return messageContent.StartsWith(_prefix);
        }

        private static bool HasCommand(string targetCommand)
        {
            foreach (string command in _commands)
            {
                if (command.ToLower() == targetCommand) return true;
            }
            return false;
        }
    }
}
