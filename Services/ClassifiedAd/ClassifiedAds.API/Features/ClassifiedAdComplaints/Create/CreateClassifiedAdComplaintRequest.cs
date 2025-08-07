using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdComplaints.Create;

public class CreateClassifiedAdComplaintRequest : IRequest<Response<CreateClassifiedAdComplaintResponse>>
{
    public Guid ClassifiedAdId { get; set; }
    public int ReasonTypeId { get; set; }
    public string Reason { get; set; }
    internal string CreatedBy { get; set; }
}