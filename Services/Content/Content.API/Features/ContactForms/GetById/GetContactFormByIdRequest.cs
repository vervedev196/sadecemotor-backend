using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.ContactForms.GetById;

public class GetContactFormByIdRequest(Guid contactFormId) : IRequest<Response<GetContactFormByIdResponse>>
{
    public Guid ContactFormId { get; set; } = contactFormId;
}