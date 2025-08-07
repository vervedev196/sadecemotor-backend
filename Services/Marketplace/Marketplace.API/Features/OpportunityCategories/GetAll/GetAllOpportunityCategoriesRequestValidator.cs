using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategories.GetAll
{
    public class GetAllOpportunityCategoriesRequestValidator : AbstractValidator<GetAllOpportunityCategoriesRequest>
    {
        public GetAllOpportunityCategoriesRequestValidator()
        {
            RuleFor(x => x.PageIndex).GreaterThanOrEqualTo(1);
            RuleFor(x => x.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
        }
    }
}
