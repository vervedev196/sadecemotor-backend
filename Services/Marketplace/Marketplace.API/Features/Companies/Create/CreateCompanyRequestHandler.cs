using AutoMapper;
using MediatR;
using Marketplace.API.Constants;
using Marketplace.API.Exceptions;
using Marketplace.Data.Relational.Entities;
using Marketplace.Data.Relational.Interfaces;
using Marketplace.Data.Relational.Specifications.Cities;
using Marketplace.Data.Relational.Specifications.Companies;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Resolvers;

namespace Marketplace.API.Features.Companies.Create;

public class CreateCompanyRequestHandler(
    ICompanyRepository companyRepository,
    ICityRepository cityRepository,
    ITownRepository townRepository,
    IMapper mapper,
    IStorage storage) : IRequestHandler<CreateCompanyRequest, Response<CreateCompanyResponse>>
{
    public async Task<Response<CreateCompanyResponse>> Handle(CreateCompanyRequest request,
        CancellationToken cancellationToken)
    {
        if (request.CityId == null && request.TownId != null)
        {
            throw new CityNotSelectedException(ErrorMessages.CityNotSelected);
        }

        if (request.Image?.Length > CompanyConstants.MaxImageSizeInBytes)
        {
            throw new ImageSizeException(ErrorMessages.ImageSizeException);
        }

        var checkCompanySpecification = new CheckCompanyIfExistByNameSpecification(request.Name);
        var companyCheck = companyRepository.Any(checkCompanySpecification);
        if (companyCheck)
        {
            throw new CompanyAlreadyExistException(ErrorMessages.CompanyAlreadyExist);
        }

        string? imageUrl = null;
        if(request.Image != null)
        {
            string fileName = $"{Guid.NewGuid()}.webp";
            var bytes = await request.Image.FileGetByte();
            var image = SkiaSharpImageResizer.Resize(bytes);
            imageUrl = await storage.UploadFileAsync("marketplace/companies", fileName, request.Image.ContentType, image.FileContents);
        }

        var company = new Company(request.Name, imageUrl, request.StatusType, request.Address, request.Latitude, request.Longitude, request.CreatedBy);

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
            company.AddLocations(city.CityId, request.TownId);
        }

        companyRepository.Add(company);
        await companyRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateCompanyResponse>(company);
        var response = new Response<CreateCompanyResponse>(result);
        return response;
    }
}