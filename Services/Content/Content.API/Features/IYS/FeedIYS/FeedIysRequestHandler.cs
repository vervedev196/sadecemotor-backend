using Content.API.Data.Interfaces;
using Content.API.Specifications.Newsletters;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.CommunicationPermission;
using SadeceMotor.Shared.Enums;

namespace Content.API.Features.IYS.FeedIYS;

public class FeedIysRequestHandler(INewsletterRepository newsletterRepository, IBus bus) : IRequestHandler<FeedIysRequest>
{
    public async Task Handle(FeedIysRequest request, CancellationToken cancellationToken)
    {
        var feedList = newsletterRepository.GetAll(new GetNewsletterByStatusSpecification(null)).ToList();
        
        foreach (var newsletter in feedList)
        {
            await bus.Publish(new RegisterConsentEvent(CommunicationPermissionSourceType.Account, newsletter.NewletterId, AccountType.Personal, newsletter.Email,true, null, null), cancellationToken);
        }
    }
}