using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.ContactForms;
using MediatR;

namespace Content.API.Features.ContactForms.ChangeStatus;

public class ChangeContactFormStatusRequestHandler(IContactFormRepository contactFormRepository) : IRequestHandler<ChangeContactFormStatusRequest>
{
    public async Task Handle(ChangeContactFormStatusRequest request, CancellationToken cancellationToken)
    {
        var getContactFormByIdSpecification = new GetContactFormByIdSpecification(request.ContactFormId);
        var contactForm = contactFormRepository.Get(getContactFormByIdSpecification);

        if (contactForm == null)
        {
            throw new ContactFormNotFoundException(ErrorMessages.ContactFormNotFound);
        }

        contactForm.ChangeStatus(request.Status, request.MofidiedBy);
        contactFormRepository.Update(contactForm);

        await contactFormRepository.SaveAsync(cancellationToken);
    }
}