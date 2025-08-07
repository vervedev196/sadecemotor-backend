using Content.API.Enums;

namespace Content.API.Features.Agreements.GetAll;

public class GetAllAgreementsResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public AgreementType AgreementType { get; set; }
}