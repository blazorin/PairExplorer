namespace Shared.Dto;

public class DiscordHook
{
    public string content { get; set; }

    public string embeds { get; set; } = null;

    public string[] attachments = new string[1];
}