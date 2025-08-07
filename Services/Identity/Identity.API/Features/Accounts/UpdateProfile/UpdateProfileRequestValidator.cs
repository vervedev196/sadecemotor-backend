using FluentValidation;

namespace Identity.API.Features.Accounts.UpdateProfile;

public class UpdateProfileRequestValidator : AbstractValidator<UpdateProfileRequest>
{
    public UpdateProfileRequestValidator()
    {
        RuleFor(request => request.Id).NotEqual(Guid.Empty);
        RuleFor(request => request.FirstName).NotEmpty().Length(2, 50).Matches(@"^\p{L}+(?:\s\p{L}+)*$");
        RuleFor(request => request.LastName).NotEmpty().Length(2, 50).Matches(@"^\p{L}+(?:\s\p{L}+)*$");
        RuleFor(request => request.PhoneNumber).Matches(@"^(\+[0-9]{8,20})$").When(request => !string.IsNullOrEmpty(request.PhoneNumber));
        RuleFor(request => request.Email).EmailAddress();

    }
}