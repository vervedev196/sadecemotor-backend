using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Caching.Distributed;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Accounts.RequestEmailVerification;

public class RequestEmailVerificationHandler(IAccountRepository accountRepository,UserManager<Account> userManager, IEmailService emailService, ILogger<RequestEmailVerificationHandler> logger) : IRequestHandler<RequestEmailVerification>
{
    
    public async Task Handle(RequestEmailVerification verification, CancellationToken cancellationToken)
    {

        var account = accountRepository.Get(new GetAccountByIdSpecification(verification.AccountId));
        if (account == null)
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);

        if (account.EmailConfirmed)
            return;

        var token = await userManager.GenerateEmailConfirmationTokenAsync(account);
        token += Guid.NewGuid().ToString();
        
        account.SetEmailConfirmationToken(token);
        
        accountRepository.Update(account);
        await accountRepository.SaveAsync(cancellationToken);
        
        logger.LogInformation("Email verification Code {Token} created for {Email}",token,account.Email);
        
        var path = GetPathByEnvironment();
        var htmlBody = await File.ReadAllTextAsync(path, cancellationToken);

        var navigationUrl = GetNavigationUrlByEnvironment(token);;
        
        htmlBody = htmlBody.Replace("{{navigation_url}}", navigationUrl).Replace("{{name}}", account.FirstName);

        await emailService.SendAsync(new EmailData
        {
            Subject = "Sadece Motor Email Doğrulama",
            ToEmail = account.Email,
            HtmlBody = htmlBody,
            ToFullName = $"{account.FirstName} {account.LastName}",
            DynamicFields = new Dictionary<string, string>()
        }, cancellationToken);

    }
    
    private static string GetPathByEnvironment()
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        return environment switch
        {
            "Production" => "Assets/EmailTemplates/Email/EmailVerificationProduction.html",
            "PreProduction" => "Assets/EmailTemplates/Email/EmailVerificationPreProduction.html",
            _ => "Assets/EmailTemplates/Email/EmailVerification.html"
        };
    }
    
    private static string GetNavigationUrlByEnvironment(string token)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        return environment switch
        {
            "Production" => $"https://www.sadecemotor.com/email-confirmation?token={token}",
            "PreProduction" => $"https://preprod.sadecemotor.com/email-confirmation?token={token}",
            _ => $"https://dev.sadecemotor.com/email-confirmation?token={token}"
        };
    }
}