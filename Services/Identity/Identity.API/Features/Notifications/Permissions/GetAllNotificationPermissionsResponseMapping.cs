using AutoMapper;
using Identity.Data.Relational.Entities;

namespace Identity.API.Features.Notifications.Permissions;

public class GetAllNotificationPermissionsResponseMapping : Profile
{
    public GetAllNotificationPermissionsResponseMapping()
    {
        CreateMap<AccountNotificationPermission, GetAllNotificationPermissionsResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.AccountNotificationPermissionId))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.NotificationPermission.Name))
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.NotificationPermission.NotificationCategory.Name))
            .ReverseMap();
    }
}