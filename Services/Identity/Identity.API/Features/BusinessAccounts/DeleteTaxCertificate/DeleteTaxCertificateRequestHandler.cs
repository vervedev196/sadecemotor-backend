using Identity.API.Constants;
using Identity.API.Exceptions;
using Identity.Data.Relational.Interfaces;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MediatR;

namespace Identity.API.Features.BusinessAccounts.DeleteTaxCertificate;

public class DeleteTaxCertificateRequestHandler(IBusinessAccountRepository businessAccountRepository) : IRequestHandler<DeleteTaxCertificateRequest>
{
    public async Task Handle(DeleteTaxCertificateRequest request, CancellationToken cancellationToken)
    {
        var specification = new GetBusinessAccountByAccountIdSpecification(request.AccountId);
        var businessAccount = businessAccountRepository.Get(specification);

        if (businessAccount == null)
        {
            throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
        }

        businessAccount.RemoveTaxCertificate(request.ModifiedBy);
        businessAccountRepository.Update(businessAccount);
        await businessAccountRepository.SaveAsync(cancellationToken);
    }
}