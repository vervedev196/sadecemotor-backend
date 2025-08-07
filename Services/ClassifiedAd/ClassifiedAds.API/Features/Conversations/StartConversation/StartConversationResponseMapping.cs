using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.Conversations.StartConversation;

public class StartConversationResponseMapping : Profile
{
    public StartConversationResponseMapping()
    {
        CreateMap<Conversation, StartConversationResponse>()
            .ForMember(dest => dest.ClassifiedAdIdAccountId, opt => opt.MapFrom(src => src.ClassifiedAdAccountId))
            .ForMember(dest => dest.ConversationId, opt => opt.MapFrom(src => src.ConversationId))
            .ReverseMap();
    }
}