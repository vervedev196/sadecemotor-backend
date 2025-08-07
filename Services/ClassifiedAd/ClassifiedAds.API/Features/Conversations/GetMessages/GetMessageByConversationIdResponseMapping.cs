using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.Conversations.GetMessages;

public class GetMessageByConversationIdResponseMapping : Profile
{
    public GetMessageByConversationIdResponseMapping()
    {
        CreateMap<Message, GetMessageByConversationIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.MessageId))
            .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedUtc))
            .ReverseMap();
    }
}