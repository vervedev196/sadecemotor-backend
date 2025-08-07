using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdComplaints;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.API.Features.ClassifiedAds.GetById;

public class GetClassifiedAdByIdRequestHandler(
    IClassifiedAdRepository classifiedAdRepository,
    IMetadataTypeConfigRepository metadataTypeConfigRepository,
    IClassifiedAdComplaintRepository classifiedAdComplaintRepository,
    IFavoriteClassifiedAdRepository favoriteClassifiedAdRepository,
    IMapper mapper) : IRequestHandler<GetClassifiedAdByIdRequest, Response<GetClassifiedAdByIdResponse>>
{
    public async Task<Response<GetClassifiedAdByIdResponse>> Handle(GetClassifiedAdByIdRequest request, CancellationToken cancellationToken)
    {
        var classifiedAdSpecification = new GetClassifiedAdByIdSpecification(request.ClassifiedAdId,
            "Brand",
            "BrandModel",
            "BrandModel.VehicleType",
            "Category",
            "Category.ParentCategory",
            "City",
            "Town",
            "Metadata.Type",
            "Metadata.Value",
            "Media",
            "AdAcceleratePackages.AcceleratePackagePrice.AcceleratePackage");
        var classifiedAd = classifiedAdRepository.Get(classifiedAdSpecification);

        if (classifiedAd == null)
        {
            throw new ClassifiedAdNotFoundException(ErrorMessages.ClassifiedAdNotFound);
        }

        var result = mapper.Map<GetClassifiedAdByIdResponse>(classifiedAd);

        var metadataTypeConfigSpecification = new GetMetadataTypeConfigsByShowInListSpecification();
        var metadataTypeConfigs = metadataTypeConfigRepository.GetAll(metadataTypeConfigSpecification);
        var showInListMetadataTypeIds = metadataTypeConfigs.OrderBy(o => o.Order).Select(s => s.MetadataTypeId).ToList();

        result.FeaturedMetadata = result.Metadata.Where(metadata => metadata.MetadataTypeId != null && showInListMetadataTypeIds.Contains(metadata.MetadataTypeId.Value)).ToList();
        result.FeaturedMetadata = showInListMetadataTypeIds.Join(result.FeaturedMetadata, o => o, i => i.MetadataTypeId.Value, (o, i) => i).ToList();

        var complaintsSpecification = new GetAllClassifiedAdComplaintsByClassifiedAdIdSpecification(request.ClassifiedAdId);
        result.ComplaintCount = classifiedAdComplaintRepository.Count(complaintsSpecification);

        var favoriteSpecification = new GetAllFavoriteClassifiedAdByClassifiedAdIdSpecification(request.ClassifiedAdId);
        result.FavoriteCount = favoriteClassifiedAdRepository.Count(favoriteSpecification);

        var account = await IdentityGrpcClient.GetAccountById(classifiedAd.CustomerId, cancellationToken: cancellationToken);

        if (account == null || string.IsNullOrEmpty(account.AccountId))
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        result.Account = new GetClassifiedAdByIdResponseAccount()
        {
            Id = Guid.Parse(account.AccountId),
            Phone = account.Phone,
            Email = account.Email,
            FirstName = account.FirstName,
            LastName = account.LastName,
            AccountType = Enum.Parse<AccountType>(account.AccountType),
            AccountPackage = string.Join(" - ", account.AccountPackages.Select(accountPackage => accountPackage.PackageName))
        };

        var response = new Response<GetClassifiedAdByIdResponse>(result);
        return response;
    }
}