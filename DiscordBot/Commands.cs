using DSharpPlus;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.TextCommands;
using DSharpPlus.Entities;

public enum SuitCategory
{
    KamenRider,
    SuperSentai,
    Ultraman
}

public class Commands
{
    private static string _showName = "Kamen Rider Kuuga";
    private static string _suitName = "Kamen Rider Kuuga: Ultimate Form";
    private static string _imageUrl = "https://static.wikia.nocookie.net/kamenrider/images/e/e9/KRKu-Kuugaultimate.png/revision/latest?cb=20190210074507";

    [Command("suit")]
    public static async ValueTask SuitAsync(TextCommandContext context)
    {
        DiscordMessage discordMessage = context.Message;
        await context.Channel.DeleteMessageAsync(discordMessage);

        DiscordMessageBuilder suitMessageBuilder = GetSuitMessageBuilder();

        DiscordClient discordClient = context.Client;
        DiscordChannel discordChannel = context.Channel;
        
        DiscordMessage suitMessage = await discordClient.SendMessageAsync(discordChannel, suitMessageBuilder);
        SetRatingButtons(suitMessage);
    }

    [Command("test")]
    public static async ValueTask TestAsync(CommandContext context) =>
        await context.RespondAsync("Testing This Out");

    private static DiscordMessageBuilder GetSuitMessageBuilder()
    {
        DiscordEmbedBuilder suitEmbedBuilder = GetSuitEmbedBuilder();

        DiscordMessageBuilder suitMessageBuilder = new DiscordMessageBuilder();
        suitMessageBuilder.AddEmbed(suitEmbedBuilder);

        return suitMessageBuilder;
    }

    private static DiscordEmbedBuilder GetSuitEmbedBuilder()
    {
        DiscordEmbedBuilder discordEmbedBuilder = new DiscordEmbedBuilder()
        {
            Color = DiscordColor.Red,
            Title = "Shard's Suits",
            Description = "Rate The Suit From 1 - 10",
            ImageUrl = _imageUrl
        };
        discordEmbedBuilder.AddField("Rating Scale", "1 - Absolute Shit\n10 - Very Exquisite");
        discordEmbedBuilder.AddField(_showName, _suitName);
        discordEmbedBuilder.Build();
        return discordEmbedBuilder;
    }

    private static async void SetRatingButtons(DiscordMessage suitMessage)
    {
        string[] ratingEmojis = ["1️⃣", "2️⃣", "3️⃣", "4️⃣", "5️⃣", "6️⃣", "7️⃣", "8️⃣", "9️⃣", "🔟"];
        foreach (string ratingEmoji in ratingEmojis)
        {
            DiscordEmoji discordEmoji = DiscordEmoji.FromUnicode(ratingEmoji);
            await suitMessage.CreateReactionAsync(discordEmoji);
        }
    }
}