using Content.API.Enums;
using MediatR;

namespace Content.API.Features.Newsletters.Unsubscribe;

public class UnsubscribeFromNewletterRequest(string email, NewsletterModuleType moduleType) : IRequest
{
    public string Email { get; set; } = email;
    public NewsletterModuleType ModuleType { get; set; } = moduleType;
}