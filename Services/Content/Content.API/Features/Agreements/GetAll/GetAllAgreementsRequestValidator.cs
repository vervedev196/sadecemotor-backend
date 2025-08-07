using FluentValidation;

namespace Content.API.Features.Agreements.GetAll;

public class GetAllAgreementsRequestValidator : AbstractValidator<GetAllAgreementsRequest>
{
    public GetAllAgreementsRequestValidator()
    {
    }
}