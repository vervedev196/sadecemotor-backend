using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services.Eids.Models;

namespace Identity.API.Features.Eids.Validate;

public class EidsValidationRequest(Guid accountId, string yetkiKodu) : LoggableRequest, IRequest<Response<PersonInformationResponse>>
{
    public string YetkiKodu { get; } = yetkiKodu;
    public Guid AccountId { get; } = accountId;
}