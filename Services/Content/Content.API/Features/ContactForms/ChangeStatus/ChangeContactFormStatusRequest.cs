using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.ContactForms.ChangeStatus;

public class ChangeContactFormStatusRequest : IRequest
{
    public ContactFormStatusType Status { get; set; }
    [JsonIgnore] public string MofidiedBy { get; set; }
    [JsonIgnore] public Guid ContactFormId { get; set; }
}