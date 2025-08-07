using AutoMapper;
using ClassifiedAds.Data.Relational.Entities;

namespace ClassifiedAds.API.Features.Conversations.SendMessage;

public class SendMessageResponseMapping : Profile
{
    public SendMessageResponseMapping()
    {
        CreateMap<Message, SendMessageResponse>()
            .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src.Body))
            .ReverseMap();
    }
}