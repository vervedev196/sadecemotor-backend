using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Trainers.GetById;

public class GetTrainerByIdRequest(Guid trainerId):IRequest<Response<GetTrainerByIdResponse>>
{
    public Guid TrainerId { get; set; } = trainerId;
}