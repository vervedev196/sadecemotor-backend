using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Exceptions;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Identity.Data.Relational.Specifications.NotAllowedUserNames;
using Identity.Data.Relational.Interfaces;

namespace Identity.API.Features.Accounts.UpdateAccount;

public class UpdateAccountRequestHandler(UserManager<Account> userManager, IBus bus, INotAllowedUserNameRepository notAllowedUserNameRepository) : IRequestHandler<UpdateAccountRequest>
{
    public async Task Handle(UpdateAccountRequest request, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByIdAsync(request.Id.ToString());

        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        if (account.Email != request.Email)
        {
            account.SetEmailConfirmed(false);
        }

        if (account.PhoneNumber != request.PhoneNumber)
        {
            if (string.IsNullOrEmpty(request.PhoneNumber) && !string.IsNullOrEmpty(account.PhoneNumber))
            {
                throw new PhoneNumberCannotBeEmptyException(ErrorMessages.PhoneNumberCannotBeEmpty);
            }
            account.SetPhoneNumberConfirmed(false);
        }

        var userNameExists = await userManager.FindByNameAsync(request.UserName);
        if (userNameExists != null && userNameExists.Id != account.Id)
        {
            throw new AccountUsernameAlreadyExistException(ErrorMessages.AccountUsernameAlreadyExist);
        }

        var notAllowedUserNamesSpecification = new GetNotAllowedUserNamesSpecification();
        var notAllowedUserNames = notAllowedUserNameRepository.GetAll(notAllowedUserNamesSpecification);

        bool userNameIsAllowed = notAllowedUserNames.Any(x => x.UserName.ToLower() == request.UserName.ToLower());

        if (userNameIsAllowed)
        {
            throw new NotAllowedUserNameException(ErrorMessages.BannedUserName);
        }

        account.UpdateAccount(request.FirstName, request.LastName, request.Email, request.PhoneNumber, request.UserName, request.Gender, request.ModifiedBy);
        await userManager.UpdateAsync(account);

        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountUpdatedEvent(account.Id), cancellationToken: cancellationToken);
    }
}