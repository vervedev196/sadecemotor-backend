using MediatR;
using SadeceMotor.Shared.Models;

namespace Marketplace.API.Features.Companies.GetById;

public class GetCompanyByIdRequest(Guid companyId) : IRequest<Response<GetCompanyByIdResponse>>
{
    public Guid CompanyId { get; } = companyId;
}