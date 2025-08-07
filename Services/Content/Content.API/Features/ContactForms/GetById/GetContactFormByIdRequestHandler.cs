using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.ContactForms;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.ContactForms.GetById;

public class GetContactFormByIdRequestHandler(IContactFormRepository contactFormRepository, IMapper mapper) : IRequestHandler<GetContactFormByIdRequest, Response<GetContactFormByIdResponse>>
{
    public Task<Response<GetContactFormByIdResponse>> Handle(GetContactFormByIdRequest request, CancellationToken cancellationToken)
    {
        var getContactFormByIdSpecification = new GetContactFormByIdSpecification(request.ContactFormId);
        var contactForm = contactFormRepository.Get(getContactFormByIdSpecification);

        if (contactForm == null)
        {
            throw new ContactFormNotFoundException(ErrorMessages.ContactFormNotFound);
        }

        var result = mapper.Map<GetContactFormByIdResponse>(contactForm);
        var response = new Response<GetContactFormByIdResponse>(result);

        return Task.FromResult(response);
    }
}