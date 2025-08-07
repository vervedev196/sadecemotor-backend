using Content.API.Data.Entities;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Certificates.AccountCertificates;

public class GetAccountCertificatesRequest(Guid accountId) : IRequest<Response<List<GetAccountCertificatesResponse>>>, IRequest<Response<GetAccountCertificatesResponse>>
{
    public Guid AccountId { get; set; } = accountId;
}