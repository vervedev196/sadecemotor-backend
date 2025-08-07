using FluentValidation;

namespace ClassifiedAds.API.Features.External.GetClassifiedAdById
{
    public class ExternalGetClassifiedAdByIdRequestValidator : AbstractValidator<ExternalGetClassifiedAdByIdRequest>
    {
        public ExternalGetClassifiedAdByIdRequestValidator()
        {
            RuleFor(p => p.ClassifiedAdId).NotEqual(Guid.Empty);
        }
    }
}
