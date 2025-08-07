using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Communities.Complain;

public class ComplainCommunityRequestHandler(ICommunityComplainRepository communityComplaintRepository, IMapper mapper) : IRequestHandler<ComplainCommunityRequest, Response<ComplainCommunityResponse>>
{
    public async Task<Response<ComplainCommunityResponse>> Handle(ComplainCommunityRequest request, CancellationToken cancellationToken)
    {
        var complaint = new CommunityComplain(request.CommunityId, request.AccountId, request.Reason, request.CreatedBy);
        communityComplaintRepository.Add(complaint);
        await communityComplaintRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<ComplainCommunityResponse>(complaint);
        var response = new Response<ComplainCommunityResponse>(result);

        return response;
    }
}