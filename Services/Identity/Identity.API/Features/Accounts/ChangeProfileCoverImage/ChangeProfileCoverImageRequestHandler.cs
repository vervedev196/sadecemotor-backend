using AutoMapper;
using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.Accounts;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.ChangeProfileCoverImage;

public class ChangeProfileCoverImageRequestHandler(IAccountRepository accountRepository, IStorage storage, IMapper mapper, IBus bus) : IRequestHandler<ChangeProfileCoverImageRequest, SadeceMotor.Shared.Models.Response<ChangeProfileCoverImageResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<ChangeProfileCoverImageResponse>> Handle(ChangeProfileCoverImageRequest request, CancellationToken cancellationToken)
    {
        var accountSpecification = new GetAccountByIdSpecification(request.AccountId);
        var account = accountRepository.Get(accountSpecification);
        
        if (account == null)
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);

        var profileImage = await storage.UploadFileAsync($"accounts/{account.Id}", $"{account.FirstName.GenerateSlug()}-{account.LastName.GenerateSlug()}-{account.Id.ToString()}-{DateTime.UtcNow.Ticks}", request.File);
        account.ChangeProfileCoverImage(profileImage);
        accountRepository.Update(account);
        await accountRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountUpdatedEvent(account.Id), cancellationToken: cancellationToken);
        
        var result = mapper.Map<ChangeProfileCoverImageResponse>(account);
        return new SadeceMotor.Shared.Models.Response<ChangeProfileCoverImageResponse>(result);
    }
}