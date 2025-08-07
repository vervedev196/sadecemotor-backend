using FluentValidation;

namespace ClassifiedAds.API.Features.VehicleTypes.GetAll;

public class GetAllRequestValidator : AbstractValidator<GetAllRequest>
{
    public GetAllRequestValidator()
    {
    }
}