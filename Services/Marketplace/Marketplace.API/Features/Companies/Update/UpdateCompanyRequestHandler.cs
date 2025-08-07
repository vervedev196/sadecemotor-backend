using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.Cities;
using Marketplace.Data.Relational.Specifications.Companies;
using Marketplace.Data.Relational.Specifications.Towns;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Resolvers;

namespace Marketplace.API.Features.Companies.Update;

public class UpdateCompanyRequestHandler(
    ICompanyRepository companyRepository,
    ICityRepository cityRepository,
    ITownRepository townRepository,
    IStorage storage)
    : IRequestHandler<UpdateCompanyRequest>
{
    public async Task Handle(UpdateCompanyRequest request, CancellationToken cancellationToken)
    {
        if (request.CityId == null && request.TownId != null)
        {
            throw new CityNotSelectedException(ErrorMessages.CityNotSelected);
        }

        if (request.Image?.Length > CompanyConstants.MaxImageSizeInBytes)
        {
            throw new ImageSizeException(ErrorMessages.ImageSizeException);
        }

        var getCompanyByIdSpecification = new GetCompanyByIdSpecification(request.CompanyId);
        var company = companyRepository.Get(getCompanyByIdSpecification);
        if (company == null)
        {
            throw new CompanyNotFoundException(ErrorMessages.CompanyNotFound);
        }

        var checkCompanyNameSpecification = new CheckCompanyIfExistByNameSpecification(company.CompanyId, request.Name);
        var checkCompanyName = companyRepository.Any(checkCompanyNameSpecification);
        if (checkCompanyName)
        {
            throw new CompanyAlreadyExistException(ErrorMessages.CompanyAlreadyExist);
        }

        if (request.CityId.HasValue)
        { 
            var getCityByIdSpecification = new GetCityByIdSpecification(request.CityId.Value, "Towns");
            var city = cityRepository.Get(getCityByIdSpecification);
            
            if (city == null)
            {
                throw new CityNotFoundException(ErrorMessages.CityNotFound);
            }
            
            if (request.TownId.HasValue && city.Towns.Any(t => t.TownId == request.TownId.Value) == false)
            {
                throw new TownNotFoundException(ErrorMessages.TownNotFound);
            }
            company.UpdateLocations(city.CityId, request.TownId, request.ModifiedBy);
        }
        
        company.Update(request.Name, request.Address, request.Latitude, request.Longitude, request.ModifiedBy);

        if (request.Image?.Length > CompanyConstants.MaxImageSizeInBytes)
        {
            throw new ImageSizeException(ErrorMessages.ImageSizeException);
        }

        var imageUrl = company.ImageUrl;
        if (request.Image != null)
        {
            string fileName = $"{Guid.NewGuid()}.webp";
            var bytes = await request.Image.FileGetByte();
            var image = SkiaSharpImageResizer.Resize(bytes);
            imageUrl = await storage.UploadFileAsync("marketplace/companies", fileName, request.Image.ContentType, image.FileContents);
        }

        company.ChangeImageUrl(imageUrl, request.ModifiedBy);

        if (request.StatusType.HasValue)
        {
            company.ChangeStatusType(request.StatusType.Value, request.ModifiedBy);
        }

        companyRepository.Update(company);
        await companyRepository.SaveAsync(cancellationToken);
    }
}