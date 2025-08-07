using Grpc.Core;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Enums;
using Identity.Data.Relational.Specifications.AccountAttributes;
using Identity.Data.Relational.Specifications.AccountPackages;
using Identity.Data.Relational.Specifications.Accounts;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Protos;

namespace Identity.API.Grpc.Services;

public class IdentityGrpcService(IAccountPackageRepository accountPackageRepository, IAccountRepository accountRepository,IAccountAttributeRepository accountAttributeRepository)
    : IdentityService.IdentityServiceBase
{
    public override Task<GetAccountClassifiedAdQuotaResponse> GetClassifiedAdQuota(GetAccountClassifiedAdQuotaRequest request, ServerCallContext context)
    {
        var response = new GetAccountClassifiedAdQuotaResponse() { Quota = 0 };
        var accountPackageSpecification =
            new GetAccountPackageByFeatureTypeSpecification(Guid.Parse(request.AccountId),
                "AccountPackageFeatures.AccountPackageFeatureUsages");
        var accountPackage = accountPackageRepository.Get(accountPackageSpecification);

        if (accountPackage != null)
        {
            var accountFeature = accountPackage.AccountPackageFeatures
                .FirstOrDefault(w => w.PackageFeatureType == PackageFeatureType.ClassifiedAdQuota);
            var featureQuota = accountFeature?.PackageFeatureTypeQuota ?? 0;
            var usage = accountFeature?.AccountPackageFeatureUsages != null
                ? accountFeature.AccountPackageFeatureUsages.Sum(c =>
                    c.UsedAmount)
                : 0;
            response.Quota = featureQuota - usage;
        }

        return Task.FromResult(response);
    }

    public override Task<GetIdentityDashboardResponse> GetIdentityDashboard(GetIdentityDashboardRequest request, ServerCallContext context)
    {
        var totalCountSpecification = new GetAccountCountsSpecification();
        var totalCount = accountRepository.Count(totalCountSpecification);

        var thisWeekCountSpecification = new GetAccountCountsSpecification(weeksAgo: 0);
        var thisWeekCount = accountRepository.Count(thisWeekCountSpecification);

        var lastWeekCountSpecification = new GetAccountCountsSpecification(weeksAgo: 1);
        var lastWeekCount = accountRepository.Count(lastWeekCountSpecification);

        var weekPercentage = 100;
        if (lastWeekCount > 0)
        {
            weekPercentage = (int)Math.Round(((double)(thisWeekCount - lastWeekCount) / lastWeekCount) * 100);
        }

        var identityCounts = accountRepository.GetMonthlyCountsGroupedByGender(DateTime.UtcNow.Year);

        var monthlyCounts = new int[12];
        var femaleMonthlyCounts = new int[12];
        var maleMonthlyCounts = new int[12];
        var currentMonth = DateTime.Now.Month;
        for (var month = 1; month <= 12; month++)
        {
            if (month > currentMonth)
            {
                monthlyCounts[month - 1] = 0;
                femaleMonthlyCounts[month - 1] = 0;
                maleMonthlyCounts[month - 1] = 0;
                continue;
            }

            var count = identityCounts
                .Where(w => w.Month == month)
                .Sum(s => s.Count);
            var maleCount = identityCounts
                .Where(w => w.Month == month && w.Gender == GenderType.Male)
                .Sum(s => s.Count);
            var femaleCount = identityCounts
                .Where(w => w.Month == month && w.Gender == GenderType.Female)
                .Sum(s => s.Count);

            maleMonthlyCounts[month - 1] = maleCount;
            femaleMonthlyCounts[month - 1] = femaleCount;
            monthlyCounts[month - 1] = count;
        }

        var response = new GetIdentityDashboardResponse
        {
            TotalCount = totalCount, // Kayıtlı aktif kullanıcı sayısı
            WeekCount = thisWeekCount, // Bu hafta kayıt olan kullanıcı sayısı
            WeekPercentage = weekPercentage, // Bu hafta kayıt olan kullanıcı sayısının geçen hafta sayısına oranı
            MonthlyCount = { monthlyCounts }, // Aylık kayıt olan kullanıcı sayıları
            FemaleMonthlyCount = { femaleMonthlyCounts }, // Aylık kayıt olan kadın kullanıcı sayısı
            MaleMonthlyCount = { maleMonthlyCounts } // Aylık kayıt olan erkek kullanıcı sayısı
        };
        return Task.FromResult(response);
    }

    public override Task<GetAccountsBySearchResponse> GetAccountsBySearch(GetAccountsBySearchRequest request, ServerCallContext context)
    {
        var response = new GetAccountsBySearchResponse();
        var accountsSpecification =
            new GetAllAccountsSpecification(request.SearchKey);
        var accounts = accountRepository.GetAll(accountsSpecification).ToList();

        foreach (var account in accounts)
        {
            response.Accounts.Add(new MultipleAccountByIds
            {
                AccountId = account.Id.ToString(),
                Email = account.Email,
                FirstName = account.FirstName ?? "",
                LastName = account.LastName ?? "",
                PhoneNumber = account.PhoneNumber ?? "",
                UserName = account.UserName ?? "",
                ProfileImageUrl = account.ProfileImageUrl ?? "",
            });
        }

        return Task.FromResult(response);
    }

    public override Task<GetAccountsSummaryResponse> GetAccountsSummary(GetAccountsSummaryRequest request, ServerCallContext context)
    {
        var response = new GetAccountsSummaryResponse();
        var getAccountsSpecification =
            new GetAccountByIdListSpecification(request.AccountIds.Select(s => Guid.Parse(s)).ToList());
        var accounts = accountRepository.GetAll(getAccountsSpecification).ToList();

        foreach (var account in accounts)
        {
            response.Accounts.Add(new AccountSummary
            {
                AccountId = account.Id.ToString(),
                ImageUrl = account.ProfileImageUrl?.ToAbsoluteUrl() ?? string.Empty,
                UserName = account.UserName,
            });
        }

        return Task.FromResult(response);
    }

    public override Task<GetAccountsSummaryByEmailResponse> GetAccountsSummaryByEmail(GetAccountsSummaryByEmailRequest request, ServerCallContext context)
    {
        var getAccountsSpecification =
            new GetAccountByEmailSpecification(request.AccountEmail);
        var account = accountRepository.Get(getAccountsSpecification);

        if(account == null)
        {
            return Task.FromResult(new GetAccountsSummaryByEmailResponse());
        }
        
        var response = new GetAccountsSummaryByEmailResponse()
        {
            AccountId = account.Id.ToString(),
            ImageUrl = account.ProfileImageUrl?.ToAbsoluteUrl() ?? string.Empty,
            UserName = account.UserName,
            AccountEmail = account.Email,
            FirstName = account.FirstName,
            LastName = account.LastName,
        };

        return Task.FromResult(response);
    }

    public override Task<GetAccountsSummaryByEmailOrAccountResponse> GetAccountsSummaryByEmailOrAccount(GetAccountsSummaryByEmailOrAccountRequest request, ServerCallContext context)
    {
        var getAccountsSpecification =
            new GetAccountByEmailOrAccountSpecification(request.SearchText);
        var account = accountRepository.Get(getAccountsSpecification);
        if (account == null)
        {
            return Task.FromResult(new GetAccountsSummaryByEmailOrAccountResponse());
        }

        var response = new GetAccountsSummaryByEmailOrAccountResponse()
        {
            AccountId = account.Id.ToString(),
            ImageUrl = account.ProfileImageUrl?.ToAbsoluteUrl() ?? string.Empty,
            UserName = account.UserName,
            AccountEmail = account.Email,
            FirstName = account.FirstName,
            LastName = account.LastName,
        };

        return Task.FromResult(response);
    }

    public override Task<GetAccountByIdResponse> GetAccountById(GetAccountByIdRequest request, ServerCallContext context)
    {
        var accountId = Guid.Parse(request.AccountId);
        var accountSpecification = new GetAccountByIdSpecification(accountId, "AccountPackages.Package");
        var account = accountRepository.Get(accountSpecification);

        var response = new GetAccountByIdResponse();
        if (account == null)
        {
            return Task.FromResult(response);
        }

        response.AccountId = request.AccountId;
        response.Email = account.Email;
        response.FirstName = account.FirstName;
        response.LastName = account.LastName;
        response.ImageUrl = account.ProfileImageUrl ?? string.Empty;
        response.CoverUrl = account.ProfileCoverImageUrl ?? string.Empty;
        response.UserName = account.UserName;
        response.Phone = account.PhoneNumber ?? string.Empty;
        response.AccountType = account.AccountType.ToString();
        response.AccountPackages.AddRange(account.AccountPackages.Where(accountPackage =>
            accountPackage.Status == AccountPackageStatus.Active &&
            accountPackage.EndDate < DateTime.UtcNow).Select(accountPackage => new AccountPackageSummary
        {
            AccountPackageId = accountPackage.AccountPackageId.ToString(),
            PackageId = accountPackage.PackageId.ToString(), PackageName = accountPackage.Package.Name
        }));
        response.CreatedUtc = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(account.CreatedUtc);
        return Task.FromResult(response);
    }

    public override Task<GetAccountDetailByIdResponse> GetAccountDetailById(GetAccountDetailByIdRequest request, ServerCallContext context)
    {
        var accountId = Guid.Parse(request.AccountId);
        var accountSpecification = new GetAccountByIdSpecification(accountId, "AccountPackages.Package", "BusinessAccount");
        var account = accountRepository.Get(accountSpecification);

        var response = new GetAccountDetailByIdResponse();
        if (account == null)
        {
            return Task.FromResult(response);
        }

        response.AccountId = request.AccountId;
        response.Email = account.Email;
        response.FirstName = account.FirstName;
        response.LastName = account.LastName;
        response.ImageUrl = account.ProfileImageUrl ?? string.Empty;
        response.CoverUrl = account.ProfileCoverImageUrl ?? string.Empty;
        response.UserName = account.UserName;
        response.Phone = account.PhoneNumber ?? string.Empty;
        response.AccountType = account.AccountType.ToString();
        response.AccountPackages.AddRange(account.AccountPackages.Where(accountPackage =>
            accountPackage.Status == AccountPackageStatus.Active &&
            accountPackage.EndDate < DateTime.UtcNow).Select(accountPackage => new AccountPackageSummary
        {
            AccountPackageId = accountPackage.AccountPackageId.ToString(),
            PackageId = accountPackage.PackageId.ToString(), PackageName = accountPackage.Package.Name
        }));
        response.CreatedUtc = Google.Protobuf.WellKnownTypes.Timestamp.FromDateTime(account.CreatedUtc);
        response.Address = account.BusinessAccount?.Address ?? string.Empty;
        response.CityId = account.BusinessAccount?.CityId.ToString() ?? string.Empty;
        response.TownId = account.BusinessAccount?.TownId.ToString() ?? string.Empty;
        response.TaxNumber = account.BusinessAccount?.TaxNumber ?? string.Empty;
        response.IdentityNumber = account.BusinessAccount?.IdentityNumber ?? string.Empty;
        response.CompanyName = account.BusinessAccount?.CommercialTitle ?? account.BusinessAccount?.Name ?? string.Empty;

        return Task.FromResult(response);
    }

    public override Task<GetMultipleAccountByIdsResponse> GetMultipleAccountByIds(GetMultipleAccountByIdsRequest request, ServerCallContext context)
    {
        var response = new GetMultipleAccountByIdsResponse();
        var getAccountsSpecification =
            new GetAccountByIdListSpecification(request.AccountIds.Select(s => Guid.Parse(s)).ToList());
        var accounts = accountRepository.GetAll(getAccountsSpecification).ToList();

        foreach (var account in accounts)
        {
            response.Accounts.Add(new MultipleAccountByIds
            {
                AccountId = account.Id.ToString(),
                Email = account.Email,
                FirstName = account.FirstName ?? "",
                LastName = account.LastName ?? "",
                PhoneNumber = account.PhoneNumber ?? "",
                UserName = account.UserName ?? "",
                ProfileImageUrl = account.ProfileImageUrl ?? "",
            });
        }

        return Task.FromResult(response);
    }

    public override Task<GetPaymentCartInfoForAccountPackageResponse> GetPaymentCartInfoForAccountPackage(GetPaymentCartInfoForAccountPackageRequest request, ServerCallContext context)
    {
        var accountId = Guid.Parse(request.AccountId);
        var packageId = Guid.Parse(request.AccountPackageId);

        var accountPackageSpecification = new GetAccountPackageByAccountIdSpecification(accountId, packageId, "Package");
        var accountPackage = accountPackageRepository.Get(accountPackageSpecification);

        var response = new GetPaymentCartInfoForAccountPackageResponse();
        if (accountPackage == null)
        {
            return Task.FromResult(response);
        }

        response.CartInfo.Add(new GetPaymentCartInfoForAccountPackage()
        {
            ItemName = accountPackage.Package.Name,
            ItemId = accountPackage.AccountPackageId.ToString(),
            Amount = accountPackage.Price.Amount,
            Currency = accountPackage.Price.Currency,
            Quantity = 1
        });

        return Task.FromResult(response);
    }

    public override Task<GetAccountAttributesResponse> GetAccountAttributes(GetAccountAttributesById request, ServerCallContext context)
    {
        var accountId = Guid.Parse(request.AccountId);
        var attributes = accountAttributeRepository.GetAll(new GetAccountAttributesByAccountIdSpecification(accountId));

        var response = new GetAccountAttributesResponse();
        if (attributes == null)
        {
            return Task.FromResult(new GetAccountAttributesResponse());
        }

        foreach (var attribute in attributes)
        {
            response.Attributes.Add(new AccountAttributes
            {
                Key = attribute.Key,
                Scope = attribute.Scope.ToString(),
                ValueType = attribute.ValueType,
                Value = attribute.Value
            });
        }
        
        return Task.FromResult(response);
    }
}