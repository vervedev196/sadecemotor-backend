using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Newsletters;

public class GetNewsletterByStatusSpecification: BaseSpecification<Newsletter>
{
    public GetNewsletterByStatusSpecification(bool? isSent)
    {
        if (isSent != null)
        {
            Criteria = newsletter => newsletter.IsSent == isSent;
        }
    }
}