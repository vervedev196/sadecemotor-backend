using FluentValidation;

namespace Marketplace.API.Features.OpportunityCategories.Delete
{
    public class DeleteOpportunityCategoryRequestValidator : AbstractValidator<DeleteOpportunityCategoryRequest>
    {
        public DeleteOpportunityCategoryRequestValidator()
        {
            RuleFor(x => x.OpportunityCategoryId).NotEqual(Guid.Empty);
        }
    }
}
