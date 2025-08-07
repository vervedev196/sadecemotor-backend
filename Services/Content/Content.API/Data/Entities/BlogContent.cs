using Content.API.Data.ValueObjects;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Data.Entities;

public class BlogContent : Entity
{
    public Guid BlogContentId { get; protected set; }
    public Guid BlogCategoryId { get; protected set; }
    public Guid? AuthorId { get; protected set; }
    public string Title { get; protected set; }
    public string Description { get; protected set; }
    public string Body { get; protected set; } //html
    public string CoverImageUrl { get; protected set; }
    public string ThumbnailImageUrl { get; protected set; }
    public string Slug { get; protected set; }
    public int ReadingTime { get; protected set; }
    public int ViewCount { get; protected set; }
    public bool IsContentOfDay { get; protected set; }
    public bool IsHighlight { get; protected set; }
    public bool IsMainPageShow { get; protected set; }
    public BlogContentStatusType ContentStatus { get; protected set; }
    public ContentReaction Reaction { get; protected set; }

    public virtual BlogCategory BlogCategory { get; protected set; }
    public virtual Person Author { get; protected set; }

    private BlogContent()
    {
    }

    public BlogContent(Guid blogCategoryId, Guid? authorId, string title, string description, string body, string coverImage,
        string thumbnailImage, string slug, BlogContentStatusType contentStatus, bool isContentOfDay,
        bool isMainPageShow, bool isHighlight, string createdBy)
    {
        BlogContentId = Guid.NewGuid();
        BlogCategoryId = blogCategoryId;
        AuthorId = authorId;
        Title = title;
        Description = description;
        Body = body;
        CoverImageUrl = coverImage;
        ThumbnailImageUrl = thumbnailImage;
        Slug = !string.IsNullOrEmpty(slug) ? slug : title.GenerateSlug();
        ContentStatus = contentStatus;
        IsContentOfDay = isContentOfDay;
        IsHighlight = isHighlight;
        IsMainPageShow = isMainPageShow;
        ReadingTime = CalculateAverageReadingTime(body);
        Reaction = new ContentReaction { Speedy = 0, Passionate = 0, Innovator = 0, Cheerful = 0 };
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Update(Guid blogCategoryId, Guid? authorId, string title, string body, string coverImage,
        string thumbnailImage, string slug, BlogContentStatusType contentStatus, bool isContentOfDay,
        bool isMainPageShow, bool isHighlight, string modifiedBy, string description)
    {
        BlogCategoryId = blogCategoryId;
        AuthorId = authorId;
        Title = title;
        Body = body;
        CoverImageUrl = coverImage;
        ThumbnailImageUrl = thumbnailImage;
        Slug = slug;
        ContentStatus = contentStatus;
        IsContentOfDay = isContentOfDay;
        IsHighlight = isHighlight;
        IsMainPageShow = isMainPageShow;
        ReadingTime = CalculateAverageReadingTime(body);
        Description = description;

        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void IncreaseViewCount()
    {
        ViewCount++;
    }

    private short CalculateAverageReadingTime(string text)
    {
        var wordsPerMinute = 200; // Ortalama yetişkinin dakikada okuduğu kelime sayısı

        // Metindeki kelimeleri boşluklardan ayırarak sayıyoruz
        var wordCount = text.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

        // Metin uzunluğu ile dakikada okunan kelime sayısı arasındaki ilişkiyi kullanarak ortalama okuma süresini hesaplıyoruz
        var averageReadingTime = wordCount / wordsPerMinute;

        return Convert.ToInt16(averageReadingTime);
    }


    public void SetEmojiPoint(ContentReactionType reactionType)
    {
        switch (reactionType)
        {
            case ContentReactionType.Speedy:
                Reaction.Speedy++;
                break;
            case ContentReactionType.Passionate:
                Reaction.Passionate++;
                break;
            case ContentReactionType.Innovator:
                Reaction.Innovator++;
                break;
            case ContentReactionType.Cheerful:
                Reaction.Cheerful++;
                break;
        }
    }

    public void RemoveEmojiPoint(ContentReactionType reactionType)
    {
        switch (reactionType)
        {
            case ContentReactionType.Speedy:
                if (Reaction.Speedy > 0)
                    Reaction.Speedy--;
                break;
            case ContentReactionType.Passionate:
                if (Reaction.Passionate > 0)
                    Reaction.Passionate--;
                break;
            case ContentReactionType.Innovator:
                if (Reaction.Innovator > 0)
                    Reaction.Innovator--;
                break;
            case ContentReactionType.Cheerful:
                if (Reaction.Cheerful > 0)
                    Reaction.Cheerful--;
                break;
        }
    }

    public void RemoveCoverImage(string modifiedBy)
    {
        CoverImageUrl = string.Empty;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }

    public void RemoveThumbnailImage(string modifiedBy)
    {
        ThumbnailImageUrl = string.Empty;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}