using AutoMapper;
using Notifications.Data.Relational.Entities;

namespace Notifications.API.Features.ClassifiedAdNotificationSettings.GetByClassifiedAd;

public class GetByClassifiedAdResponseMapping : Profile
{
    public GetByClassifiedAdResponseMapping()
    {
        CreateMap<ClassifiedAdNotificationSetting, GetByClassifiedAdResponse>();
    }
}