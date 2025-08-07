using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.Get;

public class GetContentRequest(Guid? contentId, Guid? accountId, string? contentSlug) : IRequest<Response<GetContentResponse>>
{
    public Guid? ContentId { get; } = contentId;
    [JsonIgnore] public Guid? AccountId { get; } = accountId;
    public string? ContentSlug { get; } = contentSlug;
}