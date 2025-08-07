using System.Runtime.Serialization;
using MediatR;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.BrandModels.Create;

public class CreateBrandModelRequest : LoggableRequest, IRequest<Response<CreateBrandModelResponse>>
{
    internal Guid BrandId { get; set; }
    public string Name { get; set; }
    public string Slug { get; set; }
    public Guid VehicleTypeId { get; set; }
    public IFormFile? Image { get; set; }
    internal string CreatedBy { get; set; }

    public override LoggableRequestModel Loggable { get; } = new(ignoreRequestBody: true);
}