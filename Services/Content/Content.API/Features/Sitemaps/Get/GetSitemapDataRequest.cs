using Content.API.Constants;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Sitemaps.Get;

public class GetSitemapDataRequest : IRequest<Response<GetSitemapDataResponse>>
{
    public SitemapModuleType Module { get; set; }
}