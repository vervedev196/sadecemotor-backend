using System.Text;
using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Entities;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.ChangeEmail;

public class ChangeEmailRequestHandler(UserManager<Account> userManager, IDistributedCache cache, IEmailService emailService) : IRequestHandler<ChangeEmailRequest>
{
    public async Task Handle(ChangeEmailRequest request, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByIdAsync(request.AccountId.ToString());

        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var isExist = await userManager.FindByEmailAsync(request.NewEmail);
        if (isExist != null)
        {
            throw new EmailAlreadyExistsException(ErrorMessages.EmailAlreadyExists);
        }
        var otp = Random.Shared.Next(100000, 999999);
        var token = await userManager.GenerateChangeEmailTokenAsync(account, request.NewEmail);
        await cache.SetAsync($"change-email-gt-{account.Id.ToString()}", Encoding.Default.GetBytes(token), cancellationToken);
        await cache.SetAsync($"change-email-otp-{account.Id.ToString()}", Encoding.Default.GetBytes(otp.ToString()), cancellationToken);
        
        await emailService.SendAsync(new EmailData()
        {
            Subject = "Sadece Motor Mail Değiştirtme Kodu",
            ToEmail = request.NewEmail,
            HtmlBody = $"<p>Merhaba {account.FirstName},</p><p>Mail adresinizi değiştirmek için aşağıdaki kodu kullanabilirsiniz.</p><p><strong>{otp.ToString()}</strong></p>",
            ToFullName = $"{account.FirstName} {account.LastName}",
            DynamicFields = new Dictionary<string, string>()
        }, cancellationToken);
    }
}