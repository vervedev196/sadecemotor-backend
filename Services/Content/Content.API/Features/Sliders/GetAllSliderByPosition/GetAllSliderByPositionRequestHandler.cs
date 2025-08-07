using AutoMapper;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Specifications.Sliders;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Sliders.GetAllSliderByPosition;

public class
    GetAllSliderByPositionRequestHandler(ISliderRepository sliderRepository, IMapper mapper) : IRequestHandler<GetAllSliderByPositionRequest,
    Response<List<GetAllSliderByPositionResponse>>>
{
    public Task<Response<List<GetAllSliderByPositionResponse>>> Handle(GetAllSliderByPositionRequest request, CancellationToken cancellationToken)
    {
        // TODO: should be removed
        var sliderPosition = request.SliderPosition == SliderPosition.MotoparkHome ? SliderPosition.MarketplaceHome : 
            request.SliderPosition == SliderPosition.MotoparkList ? SliderPosition.MarketplaceList : request.SliderPosition;

        var slidersSpecification = new GetSliderByPositionSpecification(sliderPosition);
        var sliders = sliderRepository.GetAll(slidersSpecification);

        var result = mapper.Map<List<GetAllSliderByPositionResponse>>(sliders);
        var response = new Response<List<GetAllSliderByPositionResponse>>(result);
        
        return Task.FromResult(response);
    }
}