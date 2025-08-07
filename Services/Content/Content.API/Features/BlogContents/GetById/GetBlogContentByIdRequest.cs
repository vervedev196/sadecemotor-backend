using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogContents.GetById;

public class GetBlogContentByIdRequest(Guid blogContentId) : IRequest<Response<GetBlogContentByIdResponse>>
{
    [JsonIgnore] public Guid BlogContentId { get; } = blogContentId;
}