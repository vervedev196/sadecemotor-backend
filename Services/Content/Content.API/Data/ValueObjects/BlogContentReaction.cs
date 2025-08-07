namespace Content.API.Data.ValueObjects;

public record ContentReaction
{
    public int Speedy { get; set; }
    public int Passionate { get; set; }
    public int Innovator { get; set; }
    public int Cheerful { get; set; }
};