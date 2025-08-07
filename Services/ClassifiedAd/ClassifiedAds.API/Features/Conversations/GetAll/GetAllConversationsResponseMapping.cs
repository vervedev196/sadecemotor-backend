using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.Conversations.GetAll;

public class GetAllConversationsResponseMapping : Profile
{
    public GetAllConversationsResponseMapping()
    {
        CreateMap<Conversation, GetAllConversationsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ConversationId))
            .ForMember(dest => dest.ClassifiedAdId, opt => opt.MapFrom(src => src.ClassifiedAdId))
            .ForMember(dest => dest.ClassifiedAdAccountId, opt => opt.MapFrom(src => src.ClassifiedAdAccountId))
            .ForMember(dest => dest.FromAccountId, opt => opt.MapFrom(src => src.FromId))
            .ReverseMap();
    }
}