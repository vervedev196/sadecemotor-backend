using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.ContactForms.Create;

public class CreateContactFormRequest : IRequest
{
    [JsonIgnore]
    public Guid? AccountId { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public ContactFormType Type { get; set; }
    public string? ReCaptchaToken { get; set; }
}