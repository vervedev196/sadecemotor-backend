using AutoMapper;
using SadeceMotor.Shared.Extensions;

namespace Notifications.API.Features.AccountNotification.GetAllByGrouping;

public class GetAllByGroupingNotificationsResponseMapping : Profile
{
    public GetAllByGroupingNotificationsResponseMapping()
    {
        CreateMap<Data.Relational.Entities.AccountNotification, GetAllByGroupingNotificationsDatum>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AccountNotificationId))
            .ForMember(dest => dest.Listing, opt => opt.MapFrom(src => src.ClassifiedAdData))
            .ForMember(dest => dest.Message, opt => opt.MapFrom(src => src.ConversationMessageData))
            .ForMember(dest => dest.Social, opt => opt.MapFrom(src => src.SocialMessageData))
            .ReverseMap();

        CreateMap<Data.Relational.Entities.ClassifiedAdObject, GetAllByGroupingNotificationsClassifiedAd>()
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
        
        CreateMap<Data.Relational.Entities.ConversationMessageObject, GetAllByGroupingNotificationsConversationMessage>()
            .ReverseMap();
        
        CreateMap<Data.Relational.Entities.SocialMessageObject, GetAllByGroupingNotificationsSocialMessage>()
            .ReverseMap();
    }
}