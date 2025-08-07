using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.API.Features.ClassifiedAds.GetById;
using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.BrandModels;
using ClassifiedAds.Data.Relational.Specifications.Brands;
using ClassifiedAds.Data.Relational.Specifications.Cities;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdComplaints;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEdits;
using ClassifiedAds.Data.Relational.Specifications.FavoriteClassifiedAds;
using ClassifiedAds.Data.Relational.Specifications.MetadataTypes;
using ClassifiedAds.Data.Relational.Specifications.Towns;
using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Detail;

public class GetClassifiedAdEditByClassifiedAdIdRequestHandler(
    IClassifiedAdEditRepository classifiedAdEditRepository,
    ICityRepository cityRepository,
    ITownRepository townRepository,
    IBrandRepository brandRepository,
    IBrandModelRepository brandModelRepository,
    IFavoriteClassifiedAdRepository favoriteClassifiedAdRepository,
    IClassifiedAdComplaintRepository classifiedAdComplaintRepository,
    IMetadataTypeRepository metadataTypeRepository,
    IMapper mapper)
    : IRequestHandler<GetClassifiedAdEditByClassifiedAdIdRequest, Response<GetClassifiedAdEditByClassifiedAdIdResponse>>
{
    public async Task<Response<GetClassifiedAdEditByClassifiedAdIdResponse>> Handle(GetClassifiedAdEditByClassifiedAdIdRequest request, CancellationToken cancellationToken)
    {
        if (!request.RoleName.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }
        
        var editSpecification = new GetClassifiedAdEditByClassifiedAdIdSpecification(request.ClassifiedAdId,
            ClassifiedAdChangeStatusType.WaitingForReview,
            "ClassifiedAd",
            "ClassifiedAdEditMedias",
            "ClassifiedAd.Brand",
            "ClassifiedAd.BrandModel",
            "ClassifiedAd.BrandModel.VehicleType",
            "ClassifiedAd.Category",
            "ClassifiedAd.Category.ParentCategory",
            "ClassifiedAd.City",
            "ClassifiedAd.Town",
            "ClassifiedAd.Metadata.Type",
            "ClassifiedAd.Metadata.Value",
            "ClassifiedAd.Media",
            "ClassifiedAd.AdAcceleratePackages.AcceleratePackagePrice.AcceleratePackage");
        var dataRecord = classifiedAdEditRepository.Get(editSpecification);

        if (dataRecord == null)
        {
            throw new ClassifiedAdEditNotFoundException(ErrorMessages.ClassifiedAdEditNotFound);
        }

        var mediaRecords = dataRecord.ClassifiedAdEditMedias.ToList();

        if (dataRecord == null && mediaRecords.Count == 0)
        {
            throw new ClassifiedAdEditNotFoundException(ErrorMessages.ClassifiedAdEditNotFound);
        }

        var result = mapper.Map<GetClassifiedAdEditByClassifiedAdIdResponse>(dataRecord?.ClassifiedAd ?? mediaRecords[0].ClassifiedAd);

        if (dataRecord != null)
        {
            if (dataRecord.Data.CityId != dataRecord.ClassifiedAd.CityId)
            {
                var citySpecification = new GetCityByIdSpecification(dataRecord.Data.CityId.Value);
                var city = cityRepository.Get(citySpecification);

                if (city == null)
                {
                    throw new CityNotFoundException(ErrorMessages.CityNotFound);
                }

                result.City = new GetClassifiedAdEditByClassifiedAdIdResponseCity
                {
                    Id = city.CityId,
                    Name = city.Name
                };
            }
            else
            {
                result.City = new GetClassifiedAdEditByClassifiedAdIdResponseCity
                {
                    Id = dataRecord.ClassifiedAd.City.CityId,
                    Name = dataRecord.ClassifiedAd.City.Name
                };
            }

            if (dataRecord.Data.TownId != dataRecord.ClassifiedAd.TownId)
            {
                var townSpecification = new GetTownByIdSpecification(dataRecord.Data.TownId.Value);
                var town = townRepository.Get(townSpecification);

                if (town == null)
                {
                    throw new TownNotFoundException(ErrorMessages.TownNotFound);
                }

                result.Town = new GetClassifiedAdEditByClassifiedAdIdResponseTown
                {
                    Id = town.TownId,
                    Name = town.Name
                };
            }
            else
            {
                result.Town = new GetClassifiedAdEditByClassifiedAdIdResponseTown
                {
                    Id = dataRecord.ClassifiedAd.Town.CityId,
                    Name = dataRecord.ClassifiedAd.Town.Name
                };
            }

            if (dataRecord.Data.BrandId != dataRecord.ClassifiedAd.BrandId)
            {
                var brandSpecification = new GetBrandByIdSpecification(dataRecord.Data.BrandId.Value);
                var brand = brandRepository.Get(brandSpecification);

                if (brand == null)
                {
                    throw new BrandNotFoundException(ErrorMessages.BrandNotFound);
                }

                result.Brand = new GetClassifiedAdEditByClassifiedAdIdResponseBrand
                {
                    Id = brand.BrandId,
                    ImageUrl = brand.ImageUrl.ToAbsoluteUrl(),
                    Name = brand.Name
                };
            }
            else
            {
                result.Brand = new GetClassifiedAdEditByClassifiedAdIdResponseBrand
                {
                    Id = dataRecord.ClassifiedAd.Brand.BrandId,
                    ImageUrl = dataRecord.ClassifiedAd.Brand.ImageUrl.ToAbsoluteUrl(),
                    Name = dataRecord.ClassifiedAd.Brand.Name
                };
            }

            if (dataRecord.Data.BrandModelId != dataRecord.ClassifiedAd.BrandModelId)
            {
                var brandModelSpecification = new GetBrandModelByIdSpecification(dataRecord.Data.BrandModelId.Value, "VehicleType");
                var brandModel = brandModelRepository.Get(brandModelSpecification);

                if (brandModel == null)
                {
                    throw new BrandModelNotFoundException(ErrorMessages.BrandModelNotFound);
                }

                result.Model = new GetClassifiedAdEditByClassifiedAdIdResponseBrandModel
                {
                    Id = brandModel.BrandModelId,
                    ImageUrl = brandModel.ImageUrl.ToAbsoluteUrl(),
                    Name = brandModel.Name,
                    VehicleType = new GetClassifiedAdEditByClassifiedAdIdResponseVehicleType
                    {
                        Id = brandModel.VehicleType.VehicleTypeId,
                        ImageUrl = brandModel.VehicleType.ImageUrl.ToAbsoluteUrl(),
                        Name = brandModel.VehicleType.Name
                    }
                };
            }
            else
            {
                if (dataRecord.ClassifiedAd.BrandModel != null)
                {
                    result.Model = new GetClassifiedAdEditByClassifiedAdIdResponseBrandModel
                    {
                        Id = dataRecord.ClassifiedAd.BrandModel.BrandModelId,
                        ImageUrl = dataRecord.ClassifiedAd.BrandModel.ImageUrl.ToAbsoluteUrl(),
                        Name = dataRecord.ClassifiedAd.BrandModel.Name,
                        VehicleType = new GetClassifiedAdEditByClassifiedAdIdResponseVehicleType
                        {
                            Id = dataRecord.ClassifiedAd.BrandModel.VehicleType.VehicleTypeId,
                            ImageUrl = dataRecord.ClassifiedAd.BrandModel.VehicleType.ImageUrl.ToAbsoluteUrl(),
                            Name = dataRecord.ClassifiedAd.BrandModel.VehicleType.Name
                        }
                    };
                }
            }

            result.Price = dataRecord.Data?.Price;
            result.Title = dataRecord.Data?.Title;
            result.Description = dataRecord.Data?.Description;
            result.ImpressionCount = dataRecord.ClassifiedAd.ImpressionCount;
            result.PublicationEndDate = dataRecord.ClassifiedAd.PublicationEndDate;
            result.CommunicationPreference = dataRecord.ClassifiedAd.CommunicationPreference;
            result.Status = dataRecord.ChangeStatusType;


            result.Category = new GetClassifiedAdEditByClassifiedAdIdResponseCategory
            {
                Id = dataRecord.ClassifiedAd.Category.CategoryId,
                CategoryType = dataRecord.ClassifiedAd.Category.CategoryType,
                Name = dataRecord.ClassifiedAd.Category.Name,
                ParentCategory = dataRecord.ClassifiedAd.Category.ParentCategory != null
                    ? new GetClassifiedAdEditByClassifiedAdIdResponseCategory
                    {
                        Id = dataRecord.ClassifiedAd.Category.ParentCategory.CategoryId,
                        CategoryType = dataRecord.ClassifiedAd.Category.ParentCategory.CategoryType,
                        Name = dataRecord.ClassifiedAd.Category.ParentCategory.Name
                    }
                    : null
            };
            
            var metadataTypeIds = dataRecord.Data.ClassifiedAdMetadataEdits?.Select(s => s.MetadataTypeId).ToList();
            var metadataTypesSpecification = new GetMetadataTypeByIdSpecification(metadataTypeIds, "MetadataValues");
            var metadataTypes = metadataTypeRepository.GetAll(metadataTypesSpecification).ToList();
            //TODO: Refactor
            
            result.Metadata = dataRecord.Data.ClassifiedAdMetadataEdits?.Where(m => m.FormType == MetadataFormType.Detail)?
                .Select(m => new GetClassifiedAdEditByClassifiedAdIdResponseMetadata
                {
                    Text = m.Value,
                    MetadataTypeId = m.MetadataTypeId,
                    MetadataValueId = m.MetadataValueId,
                    MetadataType = metadataTypes.FirstOrDefault(mt => mt.MetadataTypeId == m.MetadataTypeId)?.Name,
                    MetadataValue = metadataTypes.FirstOrDefault(mt => mt.MetadataTypeId == m.MetadataTypeId)?.MetadataValues?.FirstOrDefault(mv => mv.MetadataValueId == m.MetadataValueId)?.Value

                }).ToList();

            result.AdditionalMetadata = dataRecord.Data.ClassifiedAdMetadataEdits?.Where(m => m.FormType == MetadataFormType.AdditionalDetail)?
                .Select(m => new GetClassifiedAdEditByClassifiedAdIdResponseMetadata
                {
                    Text = m.Value,
                    MetadataTypeId = m.MetadataTypeId,
                    MetadataValueId = m.MetadataValueId,
                    MetadataType = metadataTypes.FirstOrDefault(mt => mt.MetadataTypeId == m.MetadataTypeId)?.Name,
                    MetadataValue = metadataTypes.FirstOrDefault(mt => mt.MetadataTypeId == m.MetadataTypeId)?.MetadataValues?.FirstOrDefault(mv => mv.MetadataValueId == m.MetadataValueId)?.Value
                }).ToList();
        }

        result.Media ??= [];
        foreach (var mediaRecord in mediaRecords)
        {
            if (result.Media.Any(x => x.Id == mediaRecord.ClassifiedAdMediaId))
            {
                result.Media.Remove(result.Media.First(x => x.Id == mediaRecord.ClassifiedAdMediaId));
            }
            if (mediaRecord.DeletedBy != null)
            { 
                continue;
            }
            result.Media.Add(new GetClassifiedAdEditByClassifiedAdIdResponseMedia
            {
                Id = mediaRecord.ClassifiedAdMediaId,
                Url = mediaRecord.Url.ToAbsoluteUrl(),
                IsCover = mediaRecord.IsCover,
                Order = mediaRecord.Order,
                Type = mediaRecord.MediaType
            });
        }

        var favoriteSpecification = new GetAllFavoriteClassifiedAdByClassifiedAdIdSpecification(request.ClassifiedAdId);
        result.FavoriteCount = favoriteClassifiedAdRepository.Count(favoriteSpecification);

        var complaintsSpecification = new GetAllClassifiedAdComplaintsByClassifiedAdIdSpecification(request.ClassifiedAdId);
        result.ComplaintCount = classifiedAdComplaintRepository.Count(complaintsSpecification);
        
        var account = await IdentityGrpcClient.GetAccountById(result.CustomerId, cancellationToken: cancellationToken);

        if (account == null || string.IsNullOrEmpty(account.AccountId))
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        result.Account = new GetClassifiedAdEditByClassifiedAdIdResponseAccount
        {
            Id = Guid.Parse(account.AccountId),
            Phone = account.Phone,
            Email = account.Email,
            FirstName = account.FirstName,
            LastName = account.LastName,
            AccountType = Enum.Parse<AccountType>(account.AccountType),
            AccountPackage = string.Join(" - ", account.AccountPackages.Select(accountPackage => accountPackage.PackageName))
        };

        var response = new Response<GetClassifiedAdEditByClassifiedAdIdResponse>(result);

        return response;
    }
}