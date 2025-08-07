using AutoMapper;
using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace Identity.API.Features.BusinessAccounts.GetById;

public class GetBusinessAccountByIdRequestHandler(IBusinessAccountRepository businessAccountRepository, IMapper mapper) : IRequestHandler<GetBusinessAccountByIdRequest, Response<GetBusinessAccountByIdResponse>>
{
    public async Task<Response<GetBusinessAccountByIdResponse>> Handle(GetBusinessAccountByIdRequest request, CancellationToken cancellationToken)
    {
        var businesAccountSpecification = new GetBusinessAccountByAccountIdSpecification(request.AccountId, "Account.AccountPackages.Package");
        var businessAccount = businessAccountRepository.Get(businesAccountSpecification);

        if (businessAccount == null)
        {
            throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
        }

        var result = mapper.Map<GetBusinessAccountByIdResponse>(businessAccount);

        if (businessAccount.CityId.HasValue && businessAccount.TownId.HasValue)
        {
            var location = await ClassifiedAdGrpcClient.GetLocationInfo(businessAccount.CityId.Value, businessAccount.TownId.Value, cancellationToken: cancellationToken);
            if (location == null)
            {
                result.CityName = string.Empty;
                result.TownName = string.Empty;
            }
            else
            {
                result.CityName = location.CityName;
                result.TownName = location.TownName;
            }
        }

        var response = new Response<GetBusinessAccountByIdResponse>(result);
        return response;
    }
}