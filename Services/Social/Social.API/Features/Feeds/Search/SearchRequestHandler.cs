using AutoMapper;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Interfaces;

namespace Social.API.Features.Feeds.Search;

public class SearchRequestHandler(IElasticPostRepository elasticPostRepository, IElasticEventRepository elasticEventRepository, IElasticCommunityRepository communityRepository, IMapper mapper) 
    : IRequestHandler<SearchRequest, Response<SearchResponse>>
{
    public async Task<Response<SearchResponse>> Handle(SearchRequest request, CancellationToken cancellationToken)
    {
        var postResult = await elasticPostRepository.Search(request.Keyword, cancellationToken: cancellationToken);
        var eventResult = await elasticEventRepository.Search(request.Keyword, cancellationToken: cancellationToken);
        var communityResult = await communityRepository.Search(request.Keyword, cancellationToken: cancellationToken);
        
        var posts = mapper.Map<List<SearchResponsePost>>(postResult.Hits.Select(hit => hit.Source));
        var events = mapper.Map<List<SearchResponseEvent>>(eventResult.Hits.Select(hit => hit.Source));
        var communities = mapper.Map<List<SearchResponseCommunity>>(communityResult.Hits.Select(hit => hit.Source));

        foreach (var @event in events)
        {
            @event.MembersCount = @event.AccountEvents.Count;
            if (request.AccountId != Guid.Empty)
            {
                @event.Joined = @event.AccountEvents.Exists(account => account.AccountId == request.AccountId);
            }
            @event.Avatars = @event.AccountEvents.Where(account => !string.IsNullOrWhiteSpace(account.ProfilePicture))
                .Select(account => account.ProfilePicture?.ToAbsoluteUrl())
                .ToList();
        }
        var result = new SearchResponse
        {
            TotalPosts = (int)postResult.Total,
            TotalCommunities = (int)communityResult.Total,
            TotalEvents = (int)eventResult.Total,
            Posts = posts,
            Events = events,
            Communities = communities
        };

        var response = new Response<SearchResponse>(result);
        return response;
    }
}