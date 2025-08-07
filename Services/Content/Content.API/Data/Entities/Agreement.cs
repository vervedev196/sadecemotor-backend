using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Data.Entities;

public class Agreement : Entity
{
    public Guid AggrementId { get; protected set; }
    public AgreementType AgreementType { get; protected set; }
    public string Title { get; protected set; }
    public string Slug { get; protected set; }

    public virtual ICollection<AgreementVersion> AgreementVersions { get; protected set; }

    private Agreement()
    {
    }

    public Agreement(AgreementType agreementType, string title, string createdBy)
    {
        AggrementId = Guid.NewGuid();
        AgreementType = agreementType;
        Title = title;
        Slug = title.GenerateSlug();
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }

    public void Update(string title, string modifiedBy)
    {
        Title = title;
        Slug = title.GenerateSlug();
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}