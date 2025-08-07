using Content.API.Data.Entities;
using FluentValidation;
using Newtonsoft.Json;

namespace Content.API.Features.ContentPages.Get;

public class GetContentPageRequestValidator:AbstractValidator<GetContentPageRequest>
{
    [JsonIgnore] public Guid ContentPageId { get; set; }
}