using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.Update;

public class UpdateCategoryRequest : LoggableRequest, IRequest<Response<UpdateCategoryResponse>>
{
    internal Guid CategoryId { get; set; }
    public string Name { get; set; }
    public IFormFile? Image { get; set; }
    public bool BigCoverPhoto { get; set; } 
    public string Slug { get; set; }
    public int Order { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}