using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Sliders;
using MediatR;

namespace Content.API.Features.Sliders.Delete;

public class DeleteSliderRequestHandler(ISliderRepository sliderRepository) : IRequestHandler<DeleteSliderRequest>
{
    public async Task Handle(DeleteSliderRequest request, CancellationToken cancellationToken)
    {
        var slideSpecification = new GetSliderByIdSpecification(request.Id);
        var slide = sliderRepository.Get(slideSpecification);
        
        if (slide == null)
        {
            throw new SliderNotFoundException(ErrorMessages.SliderNotFound);
        }
        
        slide.Delete(request.DeletedBy);
        sliderRepository.Update(slide);
        
        await sliderRepository.SaveAsync(cancellationToken);
    }
}