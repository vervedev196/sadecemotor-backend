using Content.API.Data.Interfaces;
using Content.API.Specifications.Newsletters;
using MediatR;
using SadeceMotor.Shared.Messaging.JetIYS;

namespace Content.API.Features.IYS.CheckIYS;

public class CheckIYSRequestHandler(INewsletterRepository newsletterRepository, IJetIYSCommunicationPermission communicationPermissionService) : IRequestHandler<CheckIYSRequest>
{
    public async Task Handle(CheckIYSRequest request, CancellationToken cancellationToken)
    {
        var allNewsletter = newsletterRepository.GetAll(new GetNewsletterByStatusSpecification(true));
        
        foreach (var newsletter in allNewsletter)
        {
            var report = await communicationPermissionService.GetReport(newsletter.EmailTransactionId, cancellationToken);
            if (report == null)
            {
                continue;
            }

            var summary = report.Result.FirstOrDefault();
            if (summary == null)
            {
                continue;
            }

            if (summary.Status == "success")
            {
                newsletter.MarkAsChecked();
            }
            else
            {
                newsletter.MarkAsFailed();
            }

            newsletterRepository.Update(newsletter);
        }
        await newsletterRepository.SaveAsync(cancellationToken);
    }
}