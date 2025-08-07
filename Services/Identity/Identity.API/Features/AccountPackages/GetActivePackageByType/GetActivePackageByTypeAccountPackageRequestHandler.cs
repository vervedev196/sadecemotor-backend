using AutoMapper;
using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.AccountPackages;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.AccountPackages.GetActivePackageByType;

public class GetActivePackageByTypeRequestHandler(IAccountPackageRepository accountPackageRepository, IMapper mapper)
    : IRequestHandler<GetActivePackageByTypeRequest, Response<List<GetActivePackageByTypeResponse>>>
{
    public Task<Response<List<GetActivePackageByTypeResponse>>> Handle(GetActivePackageByTypeRequest request,
        CancellationToken cancellationToken)
    {
        var accountPackageSpecification = new GetAccountPackageByPackageTypeSpecification(request.AccountId,
            request.PackageType, "Package");
        var accountPackages = accountPackageRepository.GetAll(accountPackageSpecification);

        if (accountPackages == null)
        {
            throw new AccountPackageNotFoundException(ErrorMessages.AccountPackageNotFound);
        }

        var result = mapper.Map<List<GetActivePackageByTypeResponse>>(accountPackages);
        var response = new Response<List<GetActivePackageByTypeResponse>>(result);

        return Task.FromResult(response);
    }

}