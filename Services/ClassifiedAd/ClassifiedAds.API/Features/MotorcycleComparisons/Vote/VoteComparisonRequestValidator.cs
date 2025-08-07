using FluentValidation;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.Vote;

public class VoteComparisonRequestValidator : AbstractValidator<VoteComparisonRequest>
{
    public VoteComparisonRequestValidator()
    {
        RuleFor(request => request.MotorcycleComparisonId).NotEmpty();
        RuleFor(request => request.MotorcycleId).NotEmpty();
        RuleFor(request => request.VotingId).NotEmpty();
    }
}