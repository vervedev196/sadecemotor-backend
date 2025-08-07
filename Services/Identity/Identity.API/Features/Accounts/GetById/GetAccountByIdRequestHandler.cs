using AutoMapper;
using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.Accounts;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Microsoft.AspNetCore.Identity;
using Identity.Data.Relational.Entities;
using Microsoft.FeatureManagement;

namespace Identity.API.Features.Accounts.GetById;

public class GetAccountByIdRequestHandler(
    IAccountRepository accountRepository,
    IBusinessAccountRepository businessAccountRepository,
    IAccountEidsRepository accountEidsRepository,
    UserManager<Account> userManager,
    RoleManager<Role> roleManager,
    IMapper mapper,
    IFeatureManager featureManager) : IRequestHandler<GetAccountByIdRequest, Response<GetAccountByIdResponse>>
{
    public async Task<Response<GetAccountByIdResponse>> Handle(GetAccountByIdRequest request,
        CancellationToken cancellationToken)
    {
        var accountSpecification =
            new GetAccountByIdSpecification(request.AccountId, "AccountPackages.Package", "BusinessAccount");
        var account = accountRepository.Get(accountSpecification);

        if (account == null)
        {
            throw new AccountForbiddenException(ErrorMessages.AccountForbidden);
        }

        var result = mapper.Map<GetAccountByIdResponse>(account);

        if (account.AccountType == AccountType.Business)
        {
            await GetBusinessLocationAsync(request, result);
        }

        //await GetAccountAccelarationPackages(request, result);

        var classifiedAdCountResponse = await ClassifiedAdGrpcClient.GetAccountClassifiedAdCount(request.AccountId);
        if (classifiedAdCountResponse != null)
        {
            result.ActiveListings = classifiedAdCountResponse.ActiveCount;
            result.PassiveListings = classifiedAdCountResponse.PassiveCount;
            result.HasListing = classifiedAdCountResponse.Count > 0;
        }

        if (await featureManager.IsEnabledAsync("EidsConfirmation"))
        {
            var eidsStatusSpecification = new GetEidsStatusSpecification(request.AccountId);
            var eidsStatus = accountEidsRepository.Any(eidsStatusSpecification);
            result.EidsStatus = eidsStatus;
        }
        else
        {
            result.EidsStatus = true;
        }
        
        var isCmsUser = await userManager.IsInRoleAsync(account, "CMS User");
        if (isCmsUser)
        {
            result.Roles = [];
            var roles = await userManager.GetRolesAsync(account);
            if (roles.Any())
            {
                foreach (var r in roles)
                {
                    var role = await roleManager.FindByNameAsync(r);
                    if (role == null) continue;
                    var claims = await roleManager.GetClaimsAsync(role);
                    result.Roles.AddRange(claims.Select(c => c.Value));
                }
            }
        }

        var response = new Response<GetAccountByIdResponse>(result);
        return response;
    }

    private async Task GetBusinessLocationAsync(GetAccountByIdRequest request, GetAccountByIdResponse result)
    {
        var businessAccountSpecification =
            new GetBusinessAccountByAccountIdSpecification(request.AccountId);
        var businessAccount = businessAccountRepository.Get(businessAccountSpecification);
        result.LandPhone = businessAccount.LandPhone;
        result.BusinessAccountStatus = businessAccount.Status;

        if (!businessAccount.CityId.HasValue || !businessAccount.TownId.HasValue)
        {
            return;
        }

        var location =
            await ClassifiedAdGrpcClient.GetLocationInfo(businessAccount.CityId.Value, businessAccount.TownId.Value);

        if (location != null)
            result.Location = new GetAccountByIdLocation()
            {
                CityId = businessAccount.CityId.Value,
                City = location.CityName,
                TownId = businessAccount.TownId.Value,
                Town = location.TownName
            };
        else
            result.Location = new GetAccountByIdLocation();
    }

    private async Task GetAccountAccelarationPackages(GetAccountByIdRequest request, GetAccountByIdResponse result)
    {
        var acceleratePackagesByAccountIdResponse =
            await ClassifiedAdGrpcClient.GetAcceleratePackagesByAccountId(request.AccountId);

        if (acceleratePackagesByAccountIdResponse != null)
            result.AcceleratePackages = acceleratePackagesByAccountIdResponse.AcceleratedPackages.Select(
                accelerateByAccount => new ClassifiedAdAcceleratePackage()
                {
                    AcceleratePackageId = Guid.Parse(accelerateByAccount.AcceleratePackageId),
                    ClassifiedAdId = Guid.Parse(accelerateByAccount.ClassifiedAdId),
                    AcceleratePackageName = accelerateByAccount.AcceleratePackageName,
                    AcceleratePackagePeriod = accelerateByAccount.AcceleratePackagePeriod,
                    AcceleratePackegeEndTime = accelerateByAccount.AcceleratePackegeEndTime.ToDateTime()
                }).ToList();
        else
            result.AcceleratePackages = [];

        var accountClassifiedAdCount = await ClassifiedAdGrpcClient.GetAccountClassifiedAdCount(request.AccountId);
        if (accountClassifiedAdCount != null)
            result.FreeClassifiedAdQuota -= accountClassifiedAdCount.Count;
        if (result.FreeClassifiedAdQuota < 0)
            result.FreeClassifiedAdQuota = 0;
    }
}