using MediatR;
using Notifications.API.Constants;
using Notifications.API.Exceptions;
using Notifications.Data.Relational.Entities;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.ClassifiedAdNotificationSettings;
using SadeceMotor.Shared.Services;

namespace Notifications.API.Features.ClassifiedAdNotificationSettings.Update;

public class UpdateClassifiedAdNotificationSettingRequestHandler(IClassifiedAdNotificationSettingRepository classifiedAdNotificationSettingRepository) : IRequestHandler<UpdateClassifiedAdNotificationSettingRequest>
{
    public async Task Handle(UpdateClassifiedAdNotificationSettingRequest request, CancellationToken cancellationToken)
    {
        var classifiedAd = await ClassifiedAdGrpcClient.GetClassifiedAdSummary(request.ClassifiedAdId, cancellationToken);

        
        if(classifiedAd == null)
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        
        var settingSpecification =
            new GetClassifiedAdNotificationSettingByClassifiedAdSpecification(request.AccountId,
                request.ClassifiedAdId);
        var setting = classifiedAdNotificationSettingRepository.Get(settingSpecification);

        if (setting == null)
        {
            setting = new ClassifiedAdNotificationSetting(request.ClassifiedAdId, request.AccountId, request.EmailNotification,
                request.PushNotification, request.HasPriceLimit, request.PriceLimit, request.IsEnabled);

            classifiedAdNotificationSettingRepository.Add(setting);
        }
        else
        {
            setting.Update(request.EmailNotification, request.PushNotification, request.HasPriceLimit,
                request.PriceLimit, request.IsEnabled);
        }

        await classifiedAdNotificationSettingRepository.SaveAsync(cancellationToken);
    }
}