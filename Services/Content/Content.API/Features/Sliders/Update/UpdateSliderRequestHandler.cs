using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Sliders;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Resolvers;

namespace Content.API.Features.Sliders.Update;

public class UpdateSliderRequestHandler(ISliderRepository sliderRepository,
    IStorage storage, 
    IMapper mapper) : IRequestHandler<UpdateSliderRequest>
{
    public async Task Handle(UpdateSliderRequest request, CancellationToken cancellationToken)
    {
        var sliderSpecification = new GetSliderByIdSpecification(request.SliderId);
        var slider = sliderRepository.Get(sliderSpecification);
        
        if (slider == null)
        {
            throw new SliderNotFoundException(ErrorMessages.SliderNotFound);
        }
        
        var sliderOrder = sliderRepository.Get(new GetSliderByOrderSpecification(request.SliderPosition, request.Order));
        if (sliderOrder != null && sliderOrder.SliderId != request.SliderId)
        {
            throw new SliderOrderAlreadyExistsException(ErrorMessages.SliderOrderAlreadyExists);
        }
        
        var imageUrl = slider.ImageUrl;
        if(request.WebFile != null)
        {
            var bytes = await GetBytes(request.WebFile);
            var image = SkiaSharpImageResizer.ResizeWithRotate(bytes);
            imageUrl = await storage.UploadFileAsync("content-service/slider", $"{request.Title.GenerateSlug()}-{DateTime.UtcNow.Ticks}-web.webp", "images/webp", image.FileContents);
        }
        
        var mobileImageUrl = slider.MobileImageUrl;
        if(request.MobileFile != null)
        {
            var bytes = await GetBytes(request.MobileFile);
            var image = SkiaSharpImageResizer.ResizeWithRotate(bytes);
            mobileImageUrl = await storage.UploadFileAsync("content-service/slider", $"{request.Title.GenerateSlug()}-{DateTime.UtcNow.Ticks}-mobile.webp", "images/webp", image.FileContents);
        }
        
        slider.Update(request.SliderPosition, request.Title, imageUrl, mobileImageUrl, request.Url ?? string.Empty, request.Order, request.ModifiedBy);
        sliderRepository.Update(slider);
        await sliderRepository.SaveAsync(cancellationToken);
    }
    
    private async Task<byte[]> GetBytes(IFormFile file)
    {
        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);
        var result = stream.ToArray();
        return result;
    }
}