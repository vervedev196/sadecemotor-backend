using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Exceptions;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.API.Features.Accounts.UpdateProfile;

public class UpdateProfileRequestHandler(UserManager<Account> userManager, IBus bus) : IRequestHandler<UpdateProfileRequest>
{
    public async Task Handle(UpdateProfileRequest request, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByIdAsync(request.Id.ToString());

        if (account == null || account.DeletedUtc.HasValue)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }
        
        if (!string.IsNullOrEmpty(account.PhoneNumber) && account.PhoneNumberConfirmed && string.IsNullOrEmpty(request.PhoneNumber))
        {
            throw new PhoneNumberCannotBeEmptyException(ErrorMessages.PhoneNumberCannotBeEmpty);
        }
        
        account.UpdateProfile(request.FirstName, request.LastName, request.Email, request.PhoneNumber);
        account.ChangeGender(request.Gender);
        await userManager.UpdateAsync(account);
        
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountUpdatedEvent(account.Id), cancellationToken: cancellationToken);
    }
}