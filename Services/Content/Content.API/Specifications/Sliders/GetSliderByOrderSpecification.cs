using Content.API.Data.Entities;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Sliders;

public sealed class GetSliderByOrderSpecification : BaseSpecification<Slider>
{
    public GetSliderByOrderSpecification(SliderPosition sliderPosition, int order, params string[] includes)
    {
        Criteria = slider => slider.SliderPosition == sliderPosition && slider.Order == order;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}