using FluentValidation;

namespace Social.API.Features.Events.GetAllMembers;

public class GetAllEventMembersRequestValidator : AbstractValidator<GetAllEventMembersRequest>
{
    public GetAllEventMembersRequestValidator()
    {
        RuleFor(request => request.EventId).NotEqual(Guid.Empty);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1);
    }
}