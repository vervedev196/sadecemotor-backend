using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Certificates.GetAll;

public class GetAllCertificatesRequest : IRequest<PagedResponse<GetAllCertificatesResponse>>
{
    //role
    public int PageIndex { get; set; }
    public int PageSize { get; set; }
}