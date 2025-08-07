using Content.API.Data.Entities;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Sliders;

public sealed class GetSliderByIdSpecification: BaseSpecification<Slider>
{
    public GetSliderByIdSpecification(Guid sliderId, params string[] includes)
    {
        Criteria = slider => slider.SliderId == sliderId;
        
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}