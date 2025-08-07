using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.ContentPages.GetActive;

public class GetActiveContentPageRequest(ContentPageType pageType) : IRequest<Response<GetActiveContentPageResponse>>
{
    public ContentPageType PageType { get; } = pageType;
}