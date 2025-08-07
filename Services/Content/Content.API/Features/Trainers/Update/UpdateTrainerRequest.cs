using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.Trainers.Update;

public class UpdateTrainerRequest : IRequest
{
    [JsonIgnore] internal Guid TrainerId { get; set; }
    public string Title { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public IFormFile? Image { get; set; }
    [JsonIgnore] internal string ModifiedBy { get; set; }
}