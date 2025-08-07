using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Approve;

public class ApproveClassifiedAdEditByIdRequest : LoggableRequest, IRequest
{
    [JsonIgnore] public Guid ClassifiedEditId { get; set; }
    [JsonIgnore] public Guid AccountId { get; set; }
    [JsonIgnore] public string ModifiedBy { get; set; }
    [JsonIgnore] public string RoleName { get; set; }
    public ClassifiedAdChangeStatusType StatusType { get; set; }
    public string? RejectReason { get; set; }
}