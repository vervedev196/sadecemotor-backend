using Content.API.Enums;
using SadeceMotor.Shared.Enums;

namespace Content.API.Features.ContactForms.GetAll;

public class GetAllContactFormResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public Guid? AccountId { get; set; }
    public AccountType? AccountType { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public ContactFormStatusType Status { get; set; }
    public ContactFormType Type { get; set; }
}