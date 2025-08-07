using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;

namespace ClassifiedAds.API.Features.Categories.Delete;

public class DeleteCategoryRequest(Guid categoryId, string deletedBy) : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid CategoryId { get; } = categoryId;
    [JsonIgnore] public string DeletedBy { get; } = deletedBy;
}