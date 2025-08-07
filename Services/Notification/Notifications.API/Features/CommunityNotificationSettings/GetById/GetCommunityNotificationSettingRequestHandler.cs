using AutoMapper;
using MediatR;
using Notifications.API.Constants;
using Notifications.API.Exceptions;
using Notifications.Data.Relational.Interfaces;
using Notifications.Data.Relational.Specifications.CommunityNotificationSettings;
using SadeceMotor.Shared.Models;

namespace Notifications.API.Features.CommunityNotificationSettings.GetById;

public class GetCommunityNotificationSettingRequestHandler(ICommunityNotificationSettingRepository communityNotificationSettingRepository, IMapper mapper)
    : IRequestHandler<GetCommunityNotificationSettingRequest, Response<GetCommunityNotificationSettingResponse>>
{
    public Task<Response<GetCommunityNotificationSettingResponse>> Handle(GetCommunityNotificationSettingRequest request, CancellationToken cancellationToken)
    {
        var communityNotificationSettingSpecification = new GetCommunityNotificationSettingByCommunityIdSpecification(request.AccountId, request.CommunityId);
        var communityNotificationSetting = communityNotificationSettingRepository.Get(communityNotificationSettingSpecification);

        if (communityNotificationSetting == null)
        {
            throw new CommunityNotificationSettingNotFoundException(ErrorMessages.CommunityNotificationSettingNotFound);
        }

        var result = mapper.Map<GetCommunityNotificationSettingResponse>(communityNotificationSetting);
        var response = new Response<GetCommunityNotificationSettingResponse>(result);

        return Task.FromResult(response);
    }
}