using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Trainers;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Trainers.GetById;

public class GetTrainerByIdRequestHandler(ITrainerRepository trainerRepository, IMapper mapper) : IRequestHandler<GetTrainerByIdRequest, Response<GetTrainerByIdResponse>>
{
    public Task<Response<GetTrainerByIdResponse>> Handle(GetTrainerByIdRequest request, CancellationToken cancellationToken)
    {
        var getTrainerByIdSpecification = new GetTrainerByIdSpecification(request.TrainerId);
        var trainer = trainerRepository.Get(getTrainerByIdSpecification);

        if (trainer == null)
        {
            throw new TrainerNotFoundException(ErrorMessages.TrainerNotFound);
        }

        var result = mapper.Map<GetTrainerByIdResponse>(trainer);
        var response = new Response<GetTrainerByIdResponse>(result);

        return Task.FromResult(response);
    }
}