using MediatR;

namespace Content.API.Features.AuthorApplications.BecomeAuthor;

public class BecomeAuthorRequest(string email) : IRequest
{
    public string Email { get; set; } = email;
}