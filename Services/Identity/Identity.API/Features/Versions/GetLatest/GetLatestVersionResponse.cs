namespace Identity.API.Features.Versions.GetLatest;

public class GetLatestVersionResponse
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string Android { get; set; }
    public string Ios { get; set; }
}