using Content.API.Enums;
using MediatR;
using Newtonsoft.Json;

namespace Content.API.Features.Newsletters.Subscribe;

public class SubscribeToNewletterRequest(string email, NewsletterModuleType moduleType) : IRequest
{
    public string Email { get; set; } = email;
    public NewsletterModuleType ModuleType { get; set; } = moduleType;
    public bool CommunicationPermission { get; set; } = false;
    public string? ReCaptchaToken { get; set; }
}