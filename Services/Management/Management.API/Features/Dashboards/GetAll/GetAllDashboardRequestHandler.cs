using AutoMapper;
using InfluxDB.Client.Core.Exceptions;
using Management.API.Constants;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Protos;
using SadeceMotor.Shared.Services;

namespace Management.API.Features.Dashboards.GetAll;

public class GetAllDashboardRequestHandler(
    IMemoryCache memoryCache,
    IMapper mapper)
    : IRequestHandler<GetAllDashboardRequest, Response<GetAllDashboardResponse>>
{
    public async Task<Response<GetAllDashboardResponse>> Handle(
        GetAllDashboardRequest request,
        CancellationToken cancellationToken)
    {
        if (!request.RoleName.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        GetAllDashboardResponse? result = null;

        var cacheKey = CacheKeys.Dashboard();
        result = memoryCache.Get<GetAllDashboardResponse>(cacheKey);
        if (result != null)
        {
            var cachedResponse = new Response<GetAllDashboardResponse>(result.Clone());
            return cachedResponse;
        }

        var identityResult = await IdentityGrpcClient.GetIdentityDashboard(cancellationToken);
        var classifiedResult = await ClassifiedAdGrpcClient.GetClassifiedAdDashboard(cancellationToken);

        result = new GetAllDashboardResponse
        {
            Classified = GetClassifiedCounts(classifiedResult),
            Accelerate = GetAccelerateCounts(classifiedResult),
            Community = await GetCommunityCounts(request.Token, cancellationToken),
            User = GetUserCounts(identityResult),
            Gender = GetGenderCounts(identityResult)
        };

        var cacheResult = memoryCache.Set(cacheKey, result, new MemoryCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
        });

        var response = new Response<GetAllDashboardResponse>(cacheResult.Clone());

        return response;
    }

    private static GetAllDashboardResponseClassified GetClassifiedCounts(GetClassifiedAdDashboardResponse result)
    {
        var response = new GetAllDashboardResponseClassified
        {
            TotalCount = result.TotalCount, // İlan sayısı
            WeekCount = result.WeekCount, // Bu hafta oluşturulan ilan sayısı
            WeekPercentage = result.WeekPercentage, // Bu hafta oluşturulan ilan sayısının geçen hafta sayısına oranı
            MonthlyCount = result.MonthlyCount.ToList() // Aylık oluşturulan ilan sayıları
        };
        return response;
    }

    private static GetAllDashboardResponseAccelerate GetAccelerateCounts(GetClassifiedAdDashboardResponse result)
    {
        return new GetAllDashboardResponseAccelerate
        {
            TotalCount = result.AccelerateTotalCount, // Satın alınmış paket sayısı
            WeekCount = result.AccelerateWeekCount, // Bu hafta satın alınan paket sayısı
            WeekPercentage = result.AccelerateWeekPercentage // Bu hafta satın alınan paket sayısının geçen hafta sayısına oranı
        };
    }

    private static async Task<GetAllDashboardResponseCommunity> GetCommunityCounts(string bearerToken, CancellationToken cancellationToken)
    {
        var response = new GetAllDashboardResponseCommunity
        {
            TotalCount = 0, // Toplam topluluk sayısı
            WeekCount = 0, // Bu hafta oluşturulan topluluk sayısı
            WeekPercentage = 0 // Bu hafta oluşturulan topluluk sayısının geçen hafta sayısına oranı
        };
        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("Authorization", bearerToken);
        try
        {
            var socialUrl = ApiConfigurationConstants.SocialUrl + "/communities/dashboard";
            var communityResponse = await httpClient.GetFromJsonAsync<GetAllDashboardResponseCommunityDTO>(socialUrl, cancellationToken);
            if (communityResponse != null)
            {
                response = communityResponse.Data;
            }
        }
        catch (HttpRequestException ex)
        {
            Console.WriteLine($"Community count API request failed: {ex.Message}");
        }

        return response;
    }

    private static GetAllDashboardResponseUser GetUserCounts(GetIdentityDashboardResponse result)
    {
        var response = new GetAllDashboardResponseUser
        {
            TotalCount = result.TotalCount, // Kayıtlı aktif kullanıcı sayısı
            WeekCount = result.WeekCount, // Bu hafta kayıt olan kullanıcı sayısı
            WeekPercentage = result.WeekPercentage, // Bu hafta kayıt olan kullanıcı sayısının geçen hafta sayısına oranı
            MonthlyCount = result.MonthlyCount.ToList() // Aylık kayıt olan kullanıcı sayıları
        };
        return response;
    }

    private static GetAllDashboardResponseGender GetGenderCounts(GetIdentityDashboardResponse result)
    {
        var response = new GetAllDashboardResponseGender
        {
            FemaleMonthlyCount = result.FemaleMonthlyCount.ToList(), // Aylık kayıt olan kadın kullanıcı sayısı
            MaleMonthlyCount = result.MaleMonthlyCount.ToList(), // Aylık kayıt olan erkek kullanıcı sayısı
        };
        return response;
    }
}