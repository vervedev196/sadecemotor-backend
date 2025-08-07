using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.BusinessAccounts;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.BusinessAccounts.UpdateStoreInfo;

public class UpdateStoreInfoRequestHandler(IBusinessAccountRepository businessAccountRepository, IStorage storage, IBus bus) : IRequestHandler<UpdateStoreInfoRequest>
{
    public async Task Handle(UpdateStoreInfoRequest request,
        CancellationToken cancellationToken)
    {
        var businessAccountSpecification = new GetBusinessAccountByAccountIdSpecification(request.AccountId);
        var businessAccount = businessAccountRepository.Get(businessAccountSpecification);

        if (businessAccount == null)
        {
            throw new BusinessAccountNotFoundException(ErrorMessages.BusinessAccountNotFound);
        }
        
        var storeLogoUrl = request.StoreLogoFile != null
            ? await storage.UploadFileAsync("identity-service/store",$"{request.StoreName.GenerateSlug()}-{businessAccount.BusinessAccountId.ToString()}", request.StoreLogoFile)
            : businessAccount.StoreLogoUrl;
        
        businessAccount.SetStoreInfo(request.StoreName, request.StoreDescription, storeLogoUrl);
        businessAccountRepository.Update(businessAccount);
        await businessAccountRepository.SaveAsync(cancellationToken);
        
        //TODO: buna neden ihtiyaç oldu? await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountCreatedEvent(businessAccount.AccountId), cancellationToken: cancellationToken);
    }
}