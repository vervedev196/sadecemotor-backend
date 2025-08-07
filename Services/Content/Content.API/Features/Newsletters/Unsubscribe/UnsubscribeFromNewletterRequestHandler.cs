using Content.API.Data.Interfaces;
using Content.API.Specifications.Newsletters;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.CommunicationPermission;
using SadeceMotor.Shared.Enums;

namespace Content.API.Features.Newsletters.Unsubscribe;

public class UnsubscribeFromNewletterRequestHandler(INewsletterRepository newsletterRepository, IBus bus) : IRequestHandler<UnsubscribeFromNewletterRequest>
{
    public async Task Handle(UnsubscribeFromNewletterRequest request, CancellationToken cancellationToken)
    {
        var getNewsletterByEmailSpecification =new GetNewsletterByEmailSpecification(request.Email, request.ModuleType);
        var newsletter = newsletterRepository.Get(getNewsletterByEmailSpecification);
        if (newsletter != null && newsletter.IsSubscribed)
        {
            newsletter.Unsubscribe(request.Email);
            newsletterRepository.Update(newsletter);
            await newsletterRepository.SaveAsync(cancellationToken);
            await bus.Publish(new UnRegisterConsentEvent(CommunicationPermissionSourceType.Newsletter, newsletter.NewletterId, newsletter.Email, false, null, null), cancellationToken);
        }
    }
}