using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using MediatR;
using Content.API.Specifications.Sliders;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Resolvers;

namespace Content.API.Features.Sliders.Create;

public class CreateSliderRequestHandler(ISliderRepository sliderRepository, 
    IStorage storage, 
    IMapper mapper) : IRequestHandler<CreateSliderRequest, Response<CreateSliderResponse>>
{
    public async Task<Response<CreateSliderResponse>> Handle(CreateSliderRequest request, CancellationToken cancellationToken)
    {
        var sliderOrder = sliderRepository.Get(new GetSliderByOrderSpecification(request.SliderPosition, request.Order));
        if (sliderOrder != null)
        {
            throw new SliderOrderAlreadyExistsException(ErrorMessages.SliderOrderAlreadyExists);
        }
        
        var imageUrl = string.Empty;
        if(request.WebFile != null)
        {
            var bytes = await GetBytes(request.WebFile);
            var image = SkiaSharpImageResizer.ResizeWithRotate(bytes);
            imageUrl = await storage.UploadFileAsync("content-service/slider", $"{request.Title.GenerateSlug()}-{DateTime.UtcNow.Ticks}-web.webp", "images/webp", image.FileContents);
        }
        
        var mobileImageUrl = string.Empty;
        if(request.MobileFile != null)
        {
            var bytes = await GetBytes(request.MobileFile);
            var image = SkiaSharpImageResizer.ResizeWithRotate(bytes);
            mobileImageUrl = await storage.UploadFileAsync("content-service/slider", $"{request.Title.GenerateSlug()}-{DateTime.UtcNow.Ticks}-mobile.webp", "images/webp", image.FileContents);
        }
        
        var slider = new Slider(request.SliderPosition, request.Title, imageUrl, mobileImageUrl, request.Url ?? string.Empty, request.Order, request.CreatedBy);
        sliderRepository.Add(slider);
        await sliderRepository.SaveAsync(cancellationToken);
        
        var result = mapper.Map<CreateSliderResponse>(slider);
        var response = new Response<CreateSliderResponse>(result);
        
        return response;
    }
    private async Task<byte[]> GetBytes(IFormFile file)
    {
        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);
        var result = stream.ToArray();
        return result;
    }
}