using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.AppVersions;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Versions.GetLatest;

public class GetLatestVersionRequestHandler(IAppVersionRepository versioningRepository) : IRequestHandler<GetLatestVersionRequest, Response<GetLatestVersionResponse>>
{
    public Task<Response<GetLatestVersionResponse>> Handle(GetLatestVersionRequest request, CancellationToken cancellationToken)
    {
        var appVersionSpecification = new GetLatestAppVersionSpecification();
        var appVersion = versioningRepository.Get(appVersionSpecification);

        if (appVersion == null)
        {
            throw new AppVersionNotFoundException(ErrorMessages.AppVersionNotFound);
        }
        
        var result = new GetLatestVersionResponse
        {
            Title = appVersion.Title,
            Description = appVersion.Description,
            Android = appVersion.Android,
            Ios = appVersion.Ios
        };

        var response = new Response<GetLatestVersionResponse>(result);
        return Task.FromResult(response);
    }
}