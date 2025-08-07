using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.AuthorApplications.ChangeStatus;

public class ChangeBecomeAuthorStatus : IRequest
{
    public string Email { get; set; }
    public AuthorApplicationType Status { get; set; }
    [JsonIgnore]
    public string ModifiedBy { get; set; }
}