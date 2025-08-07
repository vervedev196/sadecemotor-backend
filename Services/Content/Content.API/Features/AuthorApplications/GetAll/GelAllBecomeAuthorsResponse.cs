using Content.API.Enums;

namespace Content.API.Features.AuthorApplications.GetAll;

public class GelAllBecomeAuthorsResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    public DateTime ApplicationDate { get; set; }
    public AuthorApplicationType Status { get; set; }
}