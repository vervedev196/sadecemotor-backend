using Identity.API.Constants;
using Identity.Data.Relational.Entities;
using Identity.API.Exceptions;
using MassTransit;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace Identity.API.Features.Accounts.DeleteAccountCoverImage;

public class DeleteAccountCoverImageRequestHandler(UserManager<Account> userManager, IBus bus) : IRequestHandler<DeleteAccountCoverImageRequest>
{
    public async Task Handle(DeleteAccountCoverImageRequest request, CancellationToken cancellationToken)
    {
        var account = await userManager.FindByIdAsync(request.AccountId.ToString());
        if (account == null)
        {
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
        }

        account.RemoveProfileCoverImage(request.ModifiedBy);
        var result = await userManager.UpdateAsync(account);
        
        if (result.Errors.Any())
        {
            throw new IdentityResultException(result.Errors.Select(p => p.Description));
        }
        
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountUpdatedEvent(account.Id), cancellationToken: cancellationToken);
    }
}