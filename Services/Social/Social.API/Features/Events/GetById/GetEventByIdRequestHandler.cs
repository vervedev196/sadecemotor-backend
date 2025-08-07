using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.API.Constants;
using Social.API.Exceptions;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Events.GetById;

public class GetEventByIdRequestHandler(IElasticEventRepository elasticEventRepository, IMapper mapper) : IRequestHandler<GetEventByIdRequest, Response<GetEventByIdResponse>>
{
    public async Task<Response<GetEventByIdResponse>> Handle(GetEventByIdRequest request, CancellationToken cancellationToken)
    {
        var eventResponse = await elasticEventRepository.GetEventById(request.EventId, cancellationToken);
        if (eventResponse.Hits.Count == 0)
        {
            throw new EventNotFoundException(ErrorMessages.EventNotFound);
        }

        var eventDetail = eventResponse.Hits.First().Source;
        
        var result = mapper.Map<GetEventByIdResponse>(eventDetail);
        var owner = result.AccountEvents.Find(account => account.AccountId == result.OwnerId);
        result.Owner = owner.FullName;
        result.OwnerProfilePicture = owner.ProfilePicture.ToAbsoluteUrl();
        result.Joined = result.AccountEvents.Exists(account => account.AccountId == request.AccountId);
        
        var response = new Response<GetEventByIdResponse>(result);

        return response;
    }
}