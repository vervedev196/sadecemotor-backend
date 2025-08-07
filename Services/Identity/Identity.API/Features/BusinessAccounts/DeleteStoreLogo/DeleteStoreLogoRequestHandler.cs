using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MediatR;

namespace Identity.API.Features.BusinessAccounts.DeleteStoreLogo;

public class DeleteStoreLogoRequestHandler(IBusinessAccountRepository businessAccountRepository) : IRequestHandler<DeleteStoreLogoRequest>
{
    public async Task Handle(DeleteStoreLogoRequest request, CancellationToken cancellationToken)
    {
        var specification = new GetBusinessAccountByAccountIdSpecification(request.AccountId);
        var businessAccount = businessAccountRepository.Get(specification);

        if (businessAccount == null)
        {
            throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
        }

        businessAccount.RemoveStoreLogo(request.ModifiedBy);
        businessAccountRepository.Update(businessAccount);
        await businessAccountRepository.SaveAsync(cancellationToken);
    }
}