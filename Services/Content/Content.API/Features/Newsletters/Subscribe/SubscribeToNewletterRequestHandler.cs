using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Specifications.Newsletters;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.CommunicationPermission;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Services;

namespace Content.API.Features.Newsletters.Subscribe;

public class SubscribeToNewletterRequestHandler(INewsletterRepository newsletterRepository, IBus bus, IGoogleReCaptchaService googleReCaptchaService) : IRequestHandler<SubscribeToNewletterRequest>
{
    public async Task Handle(SubscribeToNewletterRequest request, CancellationToken cancellationToken)
    {
        await googleReCaptchaService.GoogleReCaptchaCheck(request.ReCaptchaToken, "newsletter", 0.5);

        // TODO: should be removed
        var moduleType = request.ModuleType == NewsletterModuleType.Motopark ? NewsletterModuleType.Marketplace : request.ModuleType;

        var getNewsletterByEmailSpecification = new GetNewsletterByEmailSpecification(request.Email, moduleType);
        var newsletter = newsletterRepository.Get(getNewsletterByEmailSpecification);

        if (newsletter == null)
        {
            var newsLetter = new Newsletter(request.Email, request.CommunicationPermission, moduleType);
            newsletterRepository.Add(newsLetter);
        }
        else
        {
            newsletter.Subscribe(request.Email, request.CommunicationPermission);
            newsletterRepository.Update(newsletter);
        }

        await newsletterRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new RegisterConsentEvent(CommunicationPermissionSourceType.Newsletter, newsletter.NewletterId, AccountType.Personal, newsletter.Email,true,null,null), cancellationToken);
    }
}