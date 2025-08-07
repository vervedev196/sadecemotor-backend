using Content.API.Enums;
using SadeceMotor.Shared.Enums;

namespace Content.API.Features.ContactForms.GetById;

public class GetContactFormByIdResponse
{
    public Guid Id { get; set; }
    public Guid? AccountId { get; set; }
    public AccountType? AccountType { get; set; }
    public string? Name { get; set; }
    public string? Surname { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime ContactDate { get; set; }
    public ContactFormStatusType Status { get; set; }
    public ContactFormType Type { get; set; }
}