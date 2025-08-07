using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.ContactForms;

public sealed class GetContactFormByIdSpecification : BaseSpecification<ContactForm>
{
    public GetContactFormByIdSpecification(Guid contactFormId)
    {
        Criteria = form => form.ContactFormId == contactFormId;
        ApplyNoTrack(true);
    }
}