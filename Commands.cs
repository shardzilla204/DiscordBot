using DSharpPlus;
using DSharpPlus.Commands;
using DSharpPlus.Commands.Processors.TextCommands;
using DSharpPlus.Entities;
using Newtonsoft.Json;

public enum KamenRider
{
    Kuuga,
    Agito,
    Ryuki,
    Faiz,
    Blade,
    Hibiki,
    Kabuto,
    DenO,
    Kiva,
    Decade,
    W,
    OOO,
    Fourze,
    Wizard,
    Gaim,
    Drive,
    Ghost,
    ExAid,
    Build,
    ZiO,
    ZeroOne,
    Saber,
    Revice,
    Geats,
    Gotchard,
    Gavv,
    Zeztz,
    Myth,
    KamenRider
}

public enum SuperSentai
{
    Turboranger,
    Fiveman,
    Jetman,
    Zyuranger,
    Dairanger,
    Kakuranger,
    Ohranger,
    Carranger,
    Megaranger,
    Gingaman,
    GoGoFive,
    Timeranger,
    Gaoranger,
    Hurricaneger,
    Abaranger,
    Dekaranger,
    Magiranger,
    Boukenger,
    Gekiranger,
    GoOnger,
    Shinkenger,
    Goseiger,
    Gokaiger,
    GoBusters,
    Kyoryuger,
    ToQger,
    Ninninger,
    Zyuohger,
    Kyuranger,
    LupinrangerPatranger,
    Ryusoulger,
    Kiramager,
    Zenkaiger,
    Donbrothers,
    KingOhger,
    Boonboomger,
    Gozyuger
}

public enum Ultraman
{
    Tiga,
    Dyna,
    Gaia,
    Neos,
    Cosmos,
    Nexus,
    Max,
    Mebius,
    Ginga,
    GingaS,
    X,
    Orb,
    Geed,
    RB,
    Taiga,
    Z,
    Trigger,
    Decker,
    Blazar,
    Arc,
    ReturnOfUltraman,
    Omega
}

public class Commands
{
    private static string _SuitNameKey = "SuitName";
    private static string _ImageUrlKey = "ImageUrl";
    private static string _FirstAppearanceKey = "FirstAppearance";

    private static Enum _Show = SuperSentai.Zyuohger;
    private static string _Number = "377";
    private static List<Dictionary<string, string>> _Suits = new List<Dictionary<string, string>>()
    {
        new Dictionary<string, string>()
        {
            { _SuitNameKey, "" },
            { _ImageUrlKey, "" },
            // { _FirstAppearanceKey, "" },
        },
    };

    [Command("suit")]
    public static async ValueTask SuitAsync(TextCommandContext context)
    {
        DiscordMessage discordMessage = context.Message;
        await context.Channel.DeleteMessageAsync(discordMessage);

        for (int i = 0; i < _Suits.Count; i++)
        {
            string letter = _Suits.Count > 1 ? GetLetter(i) : "";
            string number = $"{_Number}{letter}";
            
            Dictionary<string, string> suitDictionary = _Suits[i];
            string suitName = suitDictionary[_SuitNameKey];
            string imageUrl = suitDictionary[_ImageUrlKey];
            string firstAppearance = suitDictionary.ContainsKey(_FirstAppearanceKey) ? suitDictionary[_FirstAppearanceKey] : "";

            DiscordMessageBuilder? suitMessageBuilder = GetSuitMessageBuilder(number, suitName, imageUrl, firstAppearance);
            if (suitMessageBuilder == null) return;

            DiscordClient discordClient = context.Client;
            DiscordChannel discordChannel = context.Channel;

            DiscordMessage suitMessage = await discordClient.SendMessageAsync(discordChannel, suitMessageBuilder);
            await SetRatingButtons(suitMessage);
        }
    }

    private static string GetLetter(int i) => i switch
    {
        0 => "a",
        1 => "b",
        2 => "c",
        3 => "d",
        4 => "e",
        5 => "f",
        6 => "g",
        7 => "h",
        8 => "i",
        9 => "j",
        10 => "k",
        11 => "l",
        12 => "m",
        13 => "n",
        14 => "o",
        15 => "p",
        16 => "q",
        17 => "r",
        18 => "s",
        19 => "t",
        20 => "u",
        21 => "v",
        22 => "w",
        23 => "x",
        24 => "y",
        25 => "z",
        _ => ""
    };

    private static DiscordMessageBuilder? GetSuitMessageBuilder(string number, string suitName, string imageUrl, string firstAppearance)
    {
        DiscordEmbedBuilder? suitEmbedBuilder = GetSuitEmbedBuilder(number, suitName, imageUrl, firstAppearance);

        if (suitEmbedBuilder == null) return null;

        DiscordMessageBuilder suitMessageBuilder = new DiscordMessageBuilder();
        suitMessageBuilder.AddEmbed(suitEmbedBuilder);

        return suitMessageBuilder;
    }

    private static DiscordEmbedBuilder? GetSuitEmbedBuilder(string number, string suitName, string imageUrl, string firstAppearance)
    {
        ShowInfo? showInfo = GetShowInfo();
        firstAppearance = string.IsNullOrEmpty(firstAppearance) ? showInfo.Name : firstAppearance;
        if (showInfo == null) return null;

        DiscordEmbedBuilder discordEmbedBuilder = new DiscordEmbedBuilder()
        {
            Color = DiscordColor.Red,
            Title = $"Shard's Suits | #{number}",
            Description = "Rate The Suit From 1 - 10",
            ImageUrl = imageUrl
        };
        discordEmbedBuilder.WithThumbnail(showInfo.Thumbnail);
        discordEmbedBuilder.AddField("Rating Scale", "1 - Absolute Shit\n10 - Very Exquisite");
        discordEmbedBuilder.AddField(firstAppearance, suitName);
        // discordEmbedBuilder.
        discordEmbedBuilder.Build();
        return discordEmbedBuilder;
    }
    // ⭐

    private static async Task SetRatingButtons(DiscordMessage suitMessage)
    {
        string[] ratingEmojis = ["1️⃣", "2️⃣", "3️⃣", "4️⃣", "5️⃣", "6️⃣", "7️⃣", "8️⃣", "9️⃣", "🔟"];
        foreach (string ratingEmoji in ratingEmojis)
        {
            DiscordEmoji discordEmoji = DiscordEmoji.FromUnicode(ratingEmoji);
            await suitMessage.CreateReactionAsync(discordEmoji);
        }
    }

    private static ShowInfo? GetShowInfo()
    {
        string showCategory = GetShowCategory(_Show);
        string showThumbnailFilePath = $"ShowInfoJSON/{showCategory}Info.json";

        if (File.Exists(showThumbnailFilePath))
        {
            string json = File.ReadAllText(showThumbnailFilePath);
            var dictionary = JsonConvert.DeserializeObject<Dictionary<string, ShowInfo>>(json);
            bool hasShowInfo = dictionary.ContainsKey(_Show.ToString());

            if (hasShowInfo)
            {
                string showName = dictionary[_Show.ToString()].Name;
                string showThumbnail = dictionary[_Show.ToString()].Thumbnail;
                string firstAppearance = dictionary.ContainsKey(_FirstAppearanceKey) ? dictionary[_Show.ToString()].FirstAppearance : showName;

                ShowInfo showInfo = new ShowInfo(showName, showThumbnail, firstAppearance);
                return showInfo;
            }
        }
        Console.WriteLine($"Couldn't Get Show Info For {_Show}. Returning \"\"");
        return null;
    }

    private static string GetShowCategory(Enum show)
    {
        if (show is KamenRider)
        {
            return "KamenRider";
        }
        else if (show is SuperSentai)
        {
            return "SuperSentai";
        }
        else if (show is Ultraman)
        {
            return "Ultraman";
        }

        Console.WriteLine("Couldn't Get Show Category. Returning \"\"");
        return "";
    }
}