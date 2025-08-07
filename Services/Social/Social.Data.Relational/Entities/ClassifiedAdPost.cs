using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Social.Data.Relational.Entities;

public class ClassifiedAdPost : Entity
{
    public Guid ClassifiedAdPostId { get; protected set; }
    public Guid PostId { get; protected set; }
    public Guid ClassifiedAdId { get; protected set; }
    public int? Number { get; protected set; }
    public string? Title { get; protected set; }
    public string? Slug { get; protected set; }
    public string? Url { get; protected set; }
    public decimal? Price { get; protected set; }
    public string? Currency { get; protected set; }
    public List<string>? Images { get; protected set; }
    public List<string>? Tags { get; protected set; }

    public virtual Post Post { get; protected set; }

    private ClassifiedAdPost()
    {
    }

    public ClassifiedAdPost(Guid postId, Guid classifiedAdId, int? number, string? title, string? slug, string? url, decimal? price, string? currency, string? createdBy)
    {
        ClassifiedAdPostId = Guid.NewGuid();
        PostId = postId;
        ClassifiedAdId = classifiedAdId;
        Number = number;
        Title = title;
        Url = url;
        Price = price;
        Currency = currency;
        Slug = slug;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Update(Guid classifiedAdId, int? number, string? title, string? slug, string? url, decimal? price, string? currency, string? modifiedBy)
    {
        ClassifiedAdId = classifiedAdId;
        Number = number;
        Title = title;
        Url = url;
        Slug = slug;
        Price = price;
        Currency = currency;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void ChangeImages(List<string>? images)
    {
        Images = images;
    }

    public void ChangeTags(List<string>? tags)
    {
        Tags = tags;
    }
}