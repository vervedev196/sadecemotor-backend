using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.MetadataForms.GetByCategoryId;

public class GetMetadataFormsByCategoryIdRequest(Guid categoryId, MetadataFormType formType, AccountType? accountType, bool getWithoutAccountType) : IRequest<Response<List<GetMetadataFormsByCategoryIdResponse>>>, ICacheableRequest
{
    public Guid CategoryId { get; } = categoryId;
    public MetadataFormType FormType { get; } = formType;
    public AccountType? AccountType { get; } = accountType;
    public bool GetWithoutAccountType { get; } = getWithoutAccountType;
    public bool Bypassed { get; } = false;
    public string Key { get; } = $"metadataForms:{categoryId}:{(int)formType}:{accountType.ToString()}:{getWithoutAccountType}";
    public TimeSpan? Expiration { get; set; }
    public TimeSpan? AbsoluteExpirationRelativeToNow { get; }
}