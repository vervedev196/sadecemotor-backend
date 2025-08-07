using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.Trainers.DeleteImage;

public class DeleteTrainerImageRequest(Guid trainerId, string modifiedBy) : IRequest
{
    [JsonIgnore] public Guid TrainerId { get; set; } = trainerId;
    [JsonIgnore] public string ModifiedBy { get; set; } = modifiedBy;
}