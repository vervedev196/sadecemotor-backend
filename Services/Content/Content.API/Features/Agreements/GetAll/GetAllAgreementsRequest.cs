using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Agreements.GetAll;

public class GetAllAgreementsRequest() : IRequest<Response<List<GetAllAgreementsResponse>>>
{
}