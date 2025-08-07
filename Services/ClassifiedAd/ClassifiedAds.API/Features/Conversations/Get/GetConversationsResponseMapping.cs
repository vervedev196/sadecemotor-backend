using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.Conversations.Get;

public class GetConversationResponseMapping : Profile
{
    public GetConversationResponseMapping()
    {
        CreateMap<Conversation, GetConversationResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ConversationId))
            .ForMember(dest => dest.FromAccountId, opt => opt.MapFrom(src => src.FromId))
            .ReverseMap();
    }
}