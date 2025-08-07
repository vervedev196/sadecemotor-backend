using FluentValidation;

namespace Social.API.Features.Discovers.GetAll;

public class GetAllDiscoversRequestValidator : AbstractValidator<GetAllDiscoversRequest>
{
    public GetAllDiscoversRequestValidator()
    {
        RuleFor(request => request.FromPostDate).NotNull();
        RuleFor(request => request.FromListingDate).NotNull();
    }
}