using Content.API.Data.Interfaces;
using Content.API.Specifications.Newsletters;
using MediatR;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Messaging.JetIYS;

namespace Content.API.Features.IYS.SendIYS;

public class SendIYSRequestHandler(INewsletterRepository newsletterRepository, IJetIYSCommunicationPermission communicationPermissionService) : IRequestHandler<SendIYSRequest>
{
    public async Task Handle(SendIYSRequest request, CancellationToken cancellationToken)
    {

        var allNewsletter = newsletterRepository.GetAll(new GetNewsletterByStatusSpecification(false));
        
        foreach (var newsletter in allNewsletter)
        {
            var consents = new ConsentsRequest
            {
                ConsentDate = newsletter.CreatedUtc.ToString("yyyy-MM-dd HH:mm:ss"),
                Source = ConsentSourceTypes.HS_WEB,
                Recipient = newsletter.Email,
                RecipientType = ConsentRecipientTypes.BIREYSEL,
                ReferenceId = newsletter.NewletterId.ToString(),
                Status = newsletter.IsSubscribed ? ConsentStatusTypes.ONAY : ConsentStatusTypes.RET,
                Type = ConsentChannelType.EPOSTA
            };
            var emailTransaction = await communicationPermissionService.Register(consents, cancellationToken);

            if (emailTransaction != null)
            {
                newsletter.SetTransaction(emailTransaction.TransactionId);
                
                newsletterRepository.Update(newsletter);
                await newsletterRepository.SaveAsync(cancellationToken);
            }
        }
        
        
       
    }
}