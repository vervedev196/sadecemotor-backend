using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.AppVersions;
using MediatR;

namespace Identity.API.Features.Versions.Update;

public class UpdateAppVersionRequestHandler(IAppVersionRepository appVersionRepository) : IRequestHandler<UpdateAppVersionRequest>
{
    public async Task Handle(UpdateAppVersionRequest request, CancellationToken cancellationToken)
    {
        var specification = new GetLatestAppVersionSpecification();
        var appVersion = appVersionRepository.Get(specification);

        if (appVersion == null)
        {
            throw new AppVersionNotFoundException(ErrorMessages.AppVersionNotFound);
        }

        appVersion.Update(request.Title!, request.Description!, request.Android!, request.Ios!);
        appVersionRepository.Update(appVersion);
        await appVersionRepository.SaveAsync(cancellationToken);
    }
}