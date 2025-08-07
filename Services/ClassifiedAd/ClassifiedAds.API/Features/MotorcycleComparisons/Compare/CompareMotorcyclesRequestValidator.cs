using FluentValidation;

namespace ClassifiedAds.API.Features.MotorcycleComparisons.Compare;

public class CompareMotorcyclesRequestValidator : AbstractValidator<CompareMotorcyclesRequest>
{
    public CompareMotorcyclesRequestValidator()
    {
        RuleFor(x => x.MotorcycleSlugs).NotEmpty()
            .Must(m => m.Count >= 2).WithMessage("Karşılatırma minimum 2 motorsiklet arasında yapılabilir.")
            .Must(m => m.Count == m.Distinct().Count()).WithMessage("Karşılatırma farklı motorsikletler arasında yapılmalı.").When(w => w.MotorcycleIds == null);
        RuleFor(x => x.MotorcycleIds).NotEmpty()
            .Must(m => m.Count >= 2).WithMessage("Karşılatırma minimum 2 motorsiklet arasında yapılabilir.")
            .Must(m => m.Count == m.Distinct().Count()).WithMessage("Karşılatırma farklı motorsikletler arasında yapılmalı.").When(w => w.MotorcycleSlugs == null);
    }
}