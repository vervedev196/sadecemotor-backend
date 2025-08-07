using AutoMapper;
using Notifications.Data.Relational.Entities;

namespace Notifications.API.Features.CommunityNotificationSettings.GetById;

public class GetCommunityNotificationSettingResponseMapping : Profile
{
    public GetCommunityNotificationSettingResponseMapping()
    {
        CreateMap<CommunityNotificationSetting, GetCommunityNotificationSettingResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.CommunityNotificationSettingId))
            .ReverseMap();
    }
}