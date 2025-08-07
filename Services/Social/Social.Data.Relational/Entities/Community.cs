using SadeceMotor.Shared.EntityFramework.Abstractions;
using Social.Data.Relational.Enums;
using Social.Data.Relational.ValueObjects;

namespace Social.Data.Relational.Entities;

public class Community : Entity
{
    public Guid CommunityId { get; protected set; }
    public Guid OwnerId { get; protected set; }
    public string Name { get; protected set; }
    public string? LogoUrl { get; protected set; }
    public string? CroppedLogoUrl { get; protected set; }
    public string? CoverImageUrl { get; protected set; }
    public string? CroppedCoverImageUrl { get; protected set; }
    public string? Description { get; protected set; }
    public ImagePosition? ImagePosition { get; protected set; }
    public CommunityPrivacyType PrivacyType { get; protected set; }
    public string? CloseReason { get; protected set; }
    
    public virtual ICollection<AccountCommunity> AccountCommunities { get; protected set; }

    private Community()
    {
    }

    public Community(Guid ownerId, string name, string? logoUrl, string? coverImageUrl, CommunityPrivacyType privacyType, string description, string createdBy)
    {
        CommunityId = Guid.NewGuid();
        OwnerId = ownerId;
        Name = name;
        Description = description;
        PrivacyType = privacyType;
        LogoUrl = logoUrl;
        CoverImageUrl = coverImageUrl;

        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void ChangeDescription(string description, string modifiedBy)
    {
        Description = description;

        ModifiedUtc = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
    }

    public void ChangeLogoUrl(string? logoUrl, string? croppedLogoUrl, string modifiedBy)
    {
        LogoUrl = logoUrl;
        CroppedLogoUrl = croppedLogoUrl;
        
        ModifiedUtc = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
    }
    
    public void ChangeCoverImageUrl(string? coverImageUrl, string? croppedCoverImageUrl, string modifiedBy)
    {
        CoverImageUrl = coverImageUrl;
        CroppedCoverImageUrl = croppedCoverImageUrl;
        
        ModifiedUtc = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
    }


    public void ChangeImagePosition(ImagePosition imagePosition, string modifiedBy)
    {
        ImagePosition = imagePosition;
        
        ModifiedUtc = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
    }
    
    public void Update(string name, string? logoUrl, string? coverImageUrl, CommunityPrivacyType privacyType, string description, string modifiedBy)
    {
        Name = name;
        LogoUrl = logoUrl;
        CoverImageUrl = coverImageUrl;
        PrivacyType = privacyType;
        Description = description;
        
        ModifiedUtc = DateTime.UtcNow;
        ModifiedBy = modifiedBy;
    }
    
    public void Close(string? reason)
    {
        CloseReason = reason;
    }
}