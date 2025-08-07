using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Persons.Create;

public class CreatePersonRequest : IRequest
{
    public string Title { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string? PhoneNumber { get; set; }
    public IFormFile? Image { get; set; }
    internal string CreatedBy { get; set; }
}