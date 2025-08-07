using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Specifications.Trainers;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Trainers.GetAll;

public class GetAllTrainersRequestHandler(ITrainerRepository trainerRepository, IMapper mapper) : IRequestHandler<GetAllTrainersRequest, PagedResponse<GetAllTrainersResponse>>
{
    public Task<PagedResponse<GetAllTrainersResponse>> Handle(GetAllTrainersRequest request, CancellationToken cancellationToken)
    {
        var getAllTrainersSpecification = new GetAllTrainersSpecification(request.PageIndex - 1, request.PageSize);
        var trainers = trainerRepository.GetAll(getAllTrainersSpecification);
        var count = trainerRepository.Count(getAllTrainersSpecification);

        var result = mapper.Map<List<GetAllTrainersResponse>>(trainers);
        var response = new PagedResponse<GetAllTrainersResponse>(result, count, request.PageIndex, request.PageSize);

        return Task.FromResult(response);
    }
}