using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.Accounts;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.API.Features.Accounts.VerifyEmail;

public class VerifyEmailRequestHandler(IAccountRepository accountRepository,UserManager<Account> userManager) : IRequestHandler<VerifyEmailRequest>
{
    public async Task Handle(VerifyEmailRequest request, CancellationToken cancellationToken)
    {

        var account = accountRepository.Get(new GetAccountByVerificationTokenSpecification(request.Token));
        if (account == null)
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        
        account.SetEmailConfirmed(true);
        accountRepository.Update(account);
        await accountRepository.SaveAsync(cancellationToken);
    }
}