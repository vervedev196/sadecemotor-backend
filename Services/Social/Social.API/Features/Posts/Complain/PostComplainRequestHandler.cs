using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.Relational.Entities;
using Social.Data.Relational.Interfaces;

namespace Social.API.Features.Posts.Complain;

public class PostComplainRequestHandler(IPostRepository postRepository, IPostComplainRepository postComplaintRepository, IMapper mapper)
    : IRequestHandler<PostComplainRequest, Response<PostComplainResponse>>
{
    public async Task<Response<PostComplainResponse>> Handle(PostComplainRequest request, CancellationToken cancellationToken)
    {
        var complaint = new PostComplain(request.PostId, request.AccountId, request.Reason, request.CreatedBy);
        postComplaintRepository.Add(complaint);
        await postComplaintRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<PostComplainResponse>(complaint);
        var response = new Response<PostComplainResponse>(result);

        return response;
    }
}