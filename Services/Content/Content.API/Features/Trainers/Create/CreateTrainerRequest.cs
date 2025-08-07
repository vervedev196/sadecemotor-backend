using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Trainers.Create;

public class CreateTrainerRequest : IRequest<Response<CreateTrainerResponse>>
{
    public string Title { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public IFormFile? Image { get; set; }
    [JsonIgnore] internal string CreatedBy { get; set; }
}