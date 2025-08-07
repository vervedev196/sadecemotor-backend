using System.Globalization;
using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.Accounts;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Identity.Data.Relational.Specifications.NotAllowedUserNames;

namespace Identity.API.Features.Accounts.ChangeName;

public class ChangeNameRequestHandler(UserManager<Account> userManager, IAccountRepository accountRepository, IBus bus,
    INotAllowedUserNameRepository notAllowedUserNameRepository, IAccountEidsRepository accountEidsRepository) : IRequestHandler<ChangeNameRequest>
{
    public async Task Handle(ChangeNameRequest request, CancellationToken cancellationToken)
    {
        var notAllowedUserNamesSpecification = new GetNotAllowedUserNamesSpecification();
        var notAllowedUserNames = notAllowedUserNameRepository.GetAll(notAllowedUserNamesSpecification);

        bool userNameIsAllowed = notAllowedUserNames.Any(x => x.UserName.ToLower() == request.Username.ToLower());

        if (userNameIsAllowed)
        {
            throw new NotAllowedUserNameException(ErrorMessages.BannedUserName);
        }

        var accountSpecification = new GetAccountByIdSpecification(request.AccountId,"AccountEids");
        var account = accountRepository.Get(accountSpecification);

        if (account == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        var accountEids = accountEidsRepository.Get(new GetEidsStatusSpecification(account.Id));
        if (accountEids != null)
        {
            throw new AccountCannotChangeAfterEidsConfirmException(ErrorMessages.UpdateAfterConfirmationNotAllowed);
        }

        var result = await userManager.SetUserNameAsync(account, request.Username);
        if (!result.Succeeded)
        {
            throw new AccountUsernameAlreadyExistException(ErrorMessages.AccountUsernameAlreadyExist);
        }
        
        account.ChangeName(FirstLetterToUpper(request.FirstName), FirstLetterToUpper(request.LastName));
        account.ChangeGender(request.Gender);
        accountRepository.Update(account);
        await accountRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountUpdatedEvent(account.Id), cancellationToken: cancellationToken);
    }
    public static string FirstLetterToUpper(string input)
    {
        if (string.IsNullOrEmpty(input))
            return input;

        CultureInfo cultureInfo = new CultureInfo("tr-TR");
        return char.ToUpper(input[0], cultureInfo) + input.Substring(1);
    }
}