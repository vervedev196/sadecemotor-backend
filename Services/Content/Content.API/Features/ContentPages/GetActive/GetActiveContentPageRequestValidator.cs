using Content.API.Data.Entities;
using FluentValidation;
using Newtonsoft.Json;

namespace Content.API.Features.ContentPages.GetActive;

public class GetActiveContentPageRequestValidator:AbstractValidator<GetActiveContentPageRequest>
{
    [JsonIgnore] public Guid ContentPageId { get; set; }
}