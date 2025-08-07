using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.API.Grpc.Constants;
using ClassifiedAds.API.Grpc.Extensions;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdAcceleratePackages;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.Towns;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using LinqKit;
using SadeceMotor.Shared.Protos;

namespace ClassifiedAds.API.Grpc.Services;

public class ClassifiedAdGrpcService(
    IClassifiedAdRepository classifiedAdRepository,
    ICityRepository cityRepository,
    ITownRepository townRepository,
    IClassifiedAdAcceleratePackageRepository classifiedAdAcceleratePackageRepository,
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    IFavoriteClassifiedAdRepository favoriteClassifiedAdRepository) : ClassifiedAdService.ClassifiedAdServiceBase
{
    public override Task<GetClassifiedAdByNumberResponse> GetClassifiedAdByNumber(GetClassifiedAdByNumberRequest request, ServerCallContext context)
    {
        var classifiedAdsSpecification = new GetClassifiedAdByNumberSpecification(request.ClassifiedAdNumber, "Media", "Metadata.Value", "Metadata.Type");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdsSpecification);

        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification);
        var tagIds = metadataTypeConfigs.OrderBy(p => p.Order).Select(s => s.MetadataTypeId).ToList();

        GetClassifiedAdByNumberResponse? result = new GetClassifiedAdByNumberResponse
        {
            ClassifiedAdId = classifiedAd.ClassifiedAdId.ToString(),
            Title = classifiedAd.Title,
            ClassifiedAdNumber = classifiedAd.ClassifiedAdNumber,
            Images = { classifiedAd.Media.Select(media => media.Url) },
            Price = classifiedAd.Price.Amount,
            Currency = classifiedAd.Price.Currency,
            Slug = $"{classifiedAd.Slug}-{classifiedAd.ClassifiedAdNumber}",
            Url = ShareUrlExtensions.GetClassifiedAdDetailShareUrl(classifiedAd.Slug, classifiedAd.ClassifiedAdNumber),
            Tags = { }
        };
        List<string> tags = [];
        foreach (var tagId in tagIds)
        {
            var tag = classifiedAd.Metadata.FirstOrDefault(m => m.Type.MetadataTypeId == tagId);
            if (tag != null)
            {
                tags.Add(string.IsNullOrWhiteSpace(tag.Text) ? tag.Value.Value : tag.Text);
            }
        }

        result.Tags.AddRange(tags);

        return Task.FromResult(result);
    }

    public override async Task<ChangeStatusResponse> ChangeStatus(ChangeStatusRequest request, ServerCallContext context)
    {
        var classifiedAdId = Guid.Parse(request.ListingId);
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(classifiedAdId);
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        var response = new ChangeStatusResponse();
        if (classifiedAd == null)
        {
            response.Error = ErrorMessages.ClassifiedAdNotFound;
            return response;
        }

        var status = request.Status switch
        {
            ChangeStatusRequest.Types.LISTING_STATUS.Active => ClassifiedAdStatusType.Active,
            ChangeStatusRequest.Types.LISTING_STATUS.Passive => ClassifiedAdStatusType.Passive,
            ChangeStatusRequest.Types.LISTING_STATUS.Delete => ClassifiedAdStatusType.Deleted,
            _ => ClassifiedAdStatusType.Draft
        };

        classifiedAd.ChangeStatus(status, request.Reason, request.ChangedBy);
        classifiedAdRepository.Update(classifiedAd);
        await classifiedAdRepository.SaveAsync();

        response.Result = true;
        return response;
    }

    public override Task<GetCartInfoByClassifiedIdResponse> GetCartInfoByClassifiedId(GetCartInfoByClassifiedIdRequest request, ServerCallContext context)
    {
        var id = Guid.Parse(request.ClassifiedId);
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(id,
            "AdAcceleratePackages",
            "AdAcceleratePackages.AcceleratePackagePrice",
            "AdAcceleratePackages.AcceleratePackagePrice.AcceleratePackage"
        );
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);
        GetCartInfoByClassifiedIdResponse? response;
        if (classifiedAd == null)
        {
            response = new GetCartInfoByClassifiedIdResponse();
            return Task.FromResult(response);
        }

        var paymentPendingItems = classifiedAd.AdAcceleratePackages
            .Where(package => package.Status == ClassifiedAdAcceleratePackageStatus.PendingPayment).ToList();

        response = new GetCartInfoByClassifiedIdResponse();
        paymentPendingItems.ForEach(f =>
        {
            var item = new GetCartInfoByClassifiedId
            {
                ItemName = f.AcceleratePackagePrice.AcceleratePackage.Name,
                ItemId = f.ClassifiedAdAcceleratePackageId.ToString(),
                ItemProductId = f.AcceleratePackagePriceId.ToString(),
                Amount = f.Price.Amount,
                Currency = f.Price.Currency,
                Quantity = 1
            };
            response.CartInfo.Add(item);
        });

        return Task.FromResult(response);
    }

    public override Task<GetLocationInfoResponse> GetLocationInfo(GetLocationInfoRequest request, ServerCallContext context)
    {
        Guid.TryParse(request.CityId, out var cityId);
        Guid.TryParse(request.TownId, out var townId);

        var response = new GetLocationInfoResponse();

        if (townId != Guid.Empty)
        {
            var townSpecification = new GetTownByIdSpecification(townId, "City");
            var town = townRepository.Get(townSpecification);

            if (town != null)
            {
                response.TownName = town.Name;
                response.CityName = town.City.Name;
            }
        }
        else if (cityId != Guid.Empty)
        {
            var citySpecification = new GetCityByIdSpecification(cityId);
            var city = cityRepository.Get(citySpecification);

            if (city != null)
            {
                response.CityName = city.Name;
            }
        }

        return Task.FromResult(response);
    }

    public override Task<GetActiveClassifiedAdCountResponse> GetActiveClassifiedAdCount(GetActiveClassifiedAdCountRequest request, ServerCallContext context)
    {
        var accountIds = new List<Guid>();
        foreach (var accountIdAsString in request.AccountIds)
        {
            Guid.TryParse(accountIdAsString, out var accountId);
            accountIds.Add(accountId);
        }

        var result = classifiedAdRepository.GetCustomerClassifiedAdCount(accountIds);

        var response = new GetActiveClassifiedAdCountResponse();

        foreach (var singleResult in result)
        {
            var singleResponse = new CustomerClassifiedAd();
            singleResponse.CustomerId = singleResult.CustomerId.ToString();
            singleResponse.ClassifiedAdCount = singleResult.ClassifiedAdCount;
            response.CustomerClassifiedAd.Add(singleResponse);
        }

        return Task.FromResult(response);
    }

    public override Task<AnyComplaintByCustomersResponse> AnyComplaintByCustomers(AnyComplaintByCustomersRequest request, ServerCallContext context)
    {
        var accountIds = new List<Guid>();
        foreach (var accountIdAsString in request.AccountIds)
        {
            Guid.TryParse(accountIdAsString, out var accountId);
            accountIds.Add(accountId);
        }

        var result = classifiedAdRepository.AnyComplaintByCustomers(accountIds);
        var response = new AnyComplaintByCustomersResponse();

        foreach (var singleResult in result)
        {
            var singleResponse = new AnyComplaintByCustomers();
            singleResponse.CustomerId = singleResult.customerId.ToString();
            singleResponse.HasComplaint = singleResult.hasComplaint;

            response.AnyComplaintByCustomer.Add(singleResponse);
        }

        return Task.FromResult(response);
    }

    public override Task<GetAccountClassifiedAdsCollectionResponse> GetAccountClassifiedAds(GetAccountClassifiedAdsRequest request, ServerCallContext context)
    {
        var accountId = Guid.Parse(request.AccountId);
        var classifiedAdsSpecification = new GetClassifiedAdByCustomerIdSpecification(accountId, ClassifiedAdStatusType.Active, "Media", "Metadata.Value", "Metadata.Type");
        var classifiedAds = classifiedAdRepository.GetAll(classifiedAdsSpecification).ToList();

        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification);
        var tagIds = metadataTypeConfigs.OrderBy(p => p.Order).Select(s => s.MetadataTypeId).ToList();

        List<GetAccountClassifiedAdsResponse>? result = null;
        if (classifiedAds.Count != 0)
        {
            result = [];
            foreach (var classifiedAd in classifiedAds)
            {
                var data = new GetAccountClassifiedAdsResponse
                {
                    ClassifiedAdId = classifiedAd.ClassifiedAdId.ToString(),
                    Title = classifiedAd.Title,
                    ClassifiedAdNumber = classifiedAd.ClassifiedAdNumber,
                    Images = { classifiedAd.Media.Select(media => media.Url) },
                    Price = classifiedAd.Price.Amount,
                    Currency = classifiedAd.Price.Currency,
                    Slug = $"{classifiedAd.Slug}-{classifiedAd.ClassifiedAdNumber}",
                    Url = ShareUrlExtensions.GetClassifiedAdDetailShareUrl(classifiedAd.Slug, classifiedAd.ClassifiedAdNumber),
                    Tags = { }
                };
                List<string> tags = [];
                foreach (var tagId in tagIds)
                {
                    var tag = classifiedAd.Metadata.FirstOrDefault(m => m.Type.MetadataTypeId == tagId);
                    if (tag != null)
                    {
                        tags.Add(string.IsNullOrWhiteSpace(tag.Text) ? tag.Value.Value : tag.Text);
                    }
                }

                data.Tags.AddRange(tags);
                result.Add(data);
            }
        }

        var response = new GetAccountClassifiedAdsCollectionResponse();
        result ??= [];
        response.ClassifiedAds.AddRange(result);
        return Task.FromResult(response);
    }

    public override Task<GetAccountIdsHaveAcceleratePackageResponse> GetAccountIdsHaveAcceleratePackage(Empty request, ServerCallContext context)
    {
        var specification = new GetCustomerIdsHaveActiveAcceleratePackageSpecification("ClassifiedAd");
        var customerIds = classifiedAdAcceleratePackageRepository.GetAll(specification).Select(caap => caap.ClassifiedAd.CustomerId).Distinct();
        var response = new GetAccountIdsHaveAcceleratePackageResponse();
        customerIds.ForEach(cid => response.AccountIds.Add(cid.ToString()));
        return Task.FromResult(response);
    }

    public override Task<GetAcceleratePackagesByAccountIdResponse> GetAcceleratePackagesByAccountId(GetAcceleratePackagesByAccountIdRequest request, ServerCallContext context)
    {
        var accountId = Guid.Parse(request.AccountId);
        var getClassifiedAdAcceleratePackageByCustomerIdSpecification = new GetAllClassifiedAdAcceleratePackagesByCustomerIdSpecification(accountId, "AcceleratePackagePrice.AcceleratePackage");
        var classifiedAdAcceleratePackages = classifiedAdAcceleratePackageRepository.GetAll(getClassifiedAdAcceleratePackageByCustomerIdSpecification).ToList();

        var result = classifiedAdAcceleratePackages.Select(classifiedAdAcceleratePackage => new AcceleratePackagesByAccountId
        {
            Id = classifiedAdAcceleratePackage.ClassifiedAdAcceleratePackageId.ToString(),
            AcceleratePackageId = classifiedAdAcceleratePackage.AcceleratePackagePrice.AcceleratePackage.AcceleratePackageId.ToString(),
            ClassifiedAdId = classifiedAdAcceleratePackage.ClassifiedAdId.ToString(),
            AcceleratePackageName = classifiedAdAcceleratePackage.AcceleratePackagePrice.AcceleratePackage.Name,
            AcceleratePackagePeriod = classifiedAdAcceleratePackage.Period.ToString(),
            AcceleratePackegeEndTime = classifiedAdAcceleratePackage.EndDate.ToTimestamp(),
            AcceleratePlace = (ACCELERATE_PLACE)classifiedAdAcceleratePackage.AcceleratePlace,
            Status = (ACCELERATE_STATUS)classifiedAdAcceleratePackage.Status
        });

        var response = new GetAcceleratePackagesByAccountIdResponse();
        response.AcceleratedPackages.AddRange(result);

        return Task.FromResult(response);
    }

    public override Task<GetClassifiedAdSummaryResponse> GetClassifiedAdSummary(GetClassifiedAdSummaryRequest request, ServerCallContext context)
    {
        var classifiedAdId = Guid.Parse(request.ClassifiedAdId);
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(classifiedAdId);
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            return Task.FromResult(default(GetClassifiedAdSummaryResponse));
        }

        var response = new GetClassifiedAdSummaryResponse()
        {
            Id = classifiedAd.ClassifiedAdId.ToString(),
            Status = classifiedAd.Status.ToString(),
            CommunicationPreference = classifiedAd.CommunicationPreference.ToString()
        };

        return Task.FromResult(response);
    }

    public override async Task<GetAccountClassifiedAdCountResponse> GetAccountClassifiedAdCount(GetAccountClassifiedAdCountRequest request, ServerCallContext context)
    {
        var accountId = Guid.Parse(request.AccountId);
        var countResult = await classifiedAdRepository.GetAccountClassifiedAdCount(accountId);

        var response = new GetAccountClassifiedAdCountResponse()
        {
            Count = countResult.totalCount,
            ActiveCount = countResult.activeCount,
            PassiveCount = countResult.passiveCount
        };

        return response;
    }

    public override Task<GetAccountsByFavoriteClassifiedAdIdResponse> GetAccountsByFavoriteClassifiedAdId(GetAccountsByFavoriteClassifiedAdIdRequest request, ServerCallContext context)
    {
        var classifiedAdId = Guid.Parse(request.ClassifiedAdId);
        var favoriteSpecification = new GetAllFavoriteClassifiedAdByClassifiedAdIdSpecification(classifiedAdId, "FavoriteClassifiedAdList");
        var accounts = favoriteClassifiedAdRepository.GetAll(favoriteSpecification);

        var response = new GetAccountsByFavoriteClassifiedAdIdResponse();
        response.Accounts.AddRange(accounts.Select(a => new GetAccountsByFavoriteClassifiedAdId()
        {
            AccountId = a.FavoriteClassifiedAdList.AccountId.ToString(),
            IsEmailEnabled = a.FavoriteClassifiedAdList.EmailNotification,
            IsPushEnabled = a.FavoriteClassifiedAdList.SmsNotification
        }));

        return Task.FromResult(response);
    }

    public override async Task<GetClassifiedAdDashboardResponse> GetClassifiedAdDashboard(GetClassifiedAdDashboardRequest request,
        ServerCallContext context)
    {
        var totalCountSpecification = new GetAllClassifiedAdsSpecification();
        var totalCount = classifiedAdRepository.Count(totalCountSpecification);

        var thisWeekCountSpecification = new GetClassfiedDashboardSpecification(weeksAgo: 0);
        var thisWeekCount = classifiedAdRepository.Count(thisWeekCountSpecification);

        var lastWeekCountSpecification = new GetClassfiedDashboardSpecification(weeksAgo: 1);
        var lastWeekCount = classifiedAdRepository.Count(lastWeekCountSpecification);

        var weekPercentage = 100;
        if (lastWeekCount > 0)
        {
            weekPercentage = (int)Math.Round(((double)(thisWeekCount - lastWeekCount) / lastWeekCount) * 100);
        }

        var classifiedMonthly = await classifiedAdRepository.GetMonthlyCountsGrouped(DateTime.UtcNow.Year);

        var monthlyCounts = new int[12];
        var currentMonth = DateTime.Now.Month;
        for (int month = 1; month <= 12; month++)
        {
            if (month > currentMonth)
            {
                monthlyCounts[month - 1] = 0;
                continue;
            }

            var count = classifiedMonthly.Where(w => w.Month == month).Sum(s => s.Count);
            monthlyCounts[month - 1] = count;
        }

        var totalAccelerateCountSpecification = new GetClassifiedAdAcceleratePackageDashboardSpecification();
        var totalAccelerateCount = classifiedAdAcceleratePackageRepository.Count(totalAccelerateCountSpecification);

        var thisWeekAccelerateCountSpecification = new GetClassifiedAdAcceleratePackageDashboardSpecification(weeksAgo: 0);
        var thisWeekAccelerateCount = classifiedAdAcceleratePackageRepository.Count(thisWeekAccelerateCountSpecification);

        var lastWeekAccelerateCountSpecification = new GetClassifiedAdAcceleratePackageDashboardSpecification(weeksAgo: 1);
        var lastWeekAccelerateCount = classifiedAdAcceleratePackageRepository.Count(lastWeekAccelerateCountSpecification);

        var weekAcceleratePercentage = 100;
        if (lastWeekAccelerateCount > 0)
        {
            weekAcceleratePercentage = (int)Math.Round(((double)(thisWeekAccelerateCount - lastWeekAccelerateCount) / lastWeekAccelerateCount) * 100);
        }

        var response = new GetClassifiedAdDashboardResponse
        {
            TotalCount = totalCount, // İlan sayısı
            WeekCount = thisWeekCount, // Bu hafta oluşturulan ilan sayısı
            WeekPercentage = weekPercentage, // Bu hafta oluşturulan ilan sayısının geçen hafta sayısına oranı
            MonthlyCount = { monthlyCounts }, // Aylık oluşturulan ilan sayıları
            AccelerateTotalCount = totalAccelerateCount, // Satın alınmış paket sayısı
            AccelerateWeekCount = thisWeekAccelerateCount, // Bu hafta satın alınan paket sayısı
            AccelerateWeekPercentage = weekAcceleratePercentage // Bu hafta satın alınan paket sayısının geçen hafta sayısına oranı
        };

        return response;
    }
}