using SadeceMotor.Shared.Interfaces;

namespace Identity.Data.Relational.Entities;

public class AppVersion : IEntity
{
    public Guid AppVersionId { get; protected set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public string Android { get; protected set; }
    public string Ios { get; protected set; }
    public DateTime CreatedAt { get; protected set; }

    private AppVersion()
    {
    }

    public AppVersion(string title, string description, string android, string ios)
    {
        AppVersionId = Guid.NewGuid();
        Title = title;
        Description = description;
        Android = android;
        Ios = ios;
        CreatedAt = DateTime.UtcNow;
    }

    public void Update(string title, string description, string android, string ios)
    {
        Title = title;
        Description = description;
        Android = android;
        Ios = ios;
    }
}