using AutoMapper;
using MediatR;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.ClassifiedAdNotificationSettings;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Features.ClassifiedAdNotificationSettings.GetByClassifiedAd;

public class GetByClassifiedAdRequestHandler(IClassifiedAdNotificationSettingRepository classifiedAdNotificationSettingRepository, IMapper mapper) : IRequestHandler<GetByClassifiedAdRequest, Response<GetByClassifiedAdResponse>>
{
    public Task<Response<GetByClassifiedAdResponse>> Handle(GetByClassifiedAdRequest request, CancellationToken cancellationToken)
    {
        var settingSpecification = new GetClassifiedAdNotificationSettingByClassifiedAdSpecification(request.AccountId, request.ClassifiedAdId);
        var setting = classifiedAdNotificationSettingRepository.Get(settingSpecification);

        if (setting == null)
            setting = new ClassifiedAdNotificationSetting(request.ClassifiedAdId, request.AccountId, false, false, false, null, false);
        
        var result = mapper.Map<GetByClassifiedAdResponse>(setting);
        var response = new Response<GetByClassifiedAdResponse>(result);
        return Task.FromResult(response);
    }
}