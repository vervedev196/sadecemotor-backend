using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Sliders;

public sealed class GetSliderByPositionSpecification: BaseSpecification<Slider>
{
    public GetSliderByPositionSpecification(SliderPosition sliderPosition)
    {
        Criteria = PredicateBuilder.New<Slider>(true);
        Criteria = Criteria.And(Criteria = slider => slider.SliderPosition == sliderPosition);
        
        ApplyNoTrack(true);
        ApplyOrderBy(o => o.Order);
    }
}