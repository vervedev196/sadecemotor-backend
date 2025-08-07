using Content.API.Enums;

namespace Content.API.Features.Agreements.Create;

public class CreateAgreementResponse
{
    public Guid Id { get; set; }
    public AgreementType AgreementType { get; set; }
    public string Title { get; set; }
}