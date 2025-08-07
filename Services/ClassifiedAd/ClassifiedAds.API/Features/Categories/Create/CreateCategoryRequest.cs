using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Categories.Create;

public class CreateCategoryRequest : LoggableRequest, IRequest<Response<CreateCategoryResponse>>
{
    public string Name { get; set; }
    public IFormFile? Image { get; set; }
    public bool BigCoverPhoto { get; set; } 
    public CategoryType CategoryType { get; set; }
    public string Slug { get; set; }
    public int Order { get; set; }
    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}