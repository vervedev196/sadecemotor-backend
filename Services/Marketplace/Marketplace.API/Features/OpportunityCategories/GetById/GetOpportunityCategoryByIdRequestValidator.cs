using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategories.GetById
{
    public class GetOpportunityCategoryByIdRequestValidator : AbstractValidator<GetOpportunityCategoryByIdRequest>
    {
        public GetOpportunityCategoryByIdRequestValidator()
        {
            RuleFor(x => x.OpportunityCategoryId).NotEqual(Guid.Empty);
        }
    }
}
