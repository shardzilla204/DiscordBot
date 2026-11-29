public class ShowInfo
{
    public ShowInfo(string name, string thumbnail, string firstAppearance)
    {
        Name = name;
        Thumbnail = thumbnail;
        FirstAppearance = firstAppearance;
    }
    public string Name { get; set; }
    public string Thumbnail { get; set; }
    public string FirstAppearance { get; set; }
}