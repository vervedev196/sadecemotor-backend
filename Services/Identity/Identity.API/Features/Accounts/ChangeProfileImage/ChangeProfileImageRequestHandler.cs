using AutoMapper;
using Identity.API.Constants;
using Identity.Data.Relational.Interfaces;
using Identity.API.Exceptions;
using Identity.Data.Relational.Specifications.Accounts;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Identity.API.Features.Accounts.ChangeProfileImage;

public class ChangeProfileImageRequestHandler(IAccountRepository accountRepository, IStorage storage, IMapper mapper, IBus bus) : IRequestHandler<ChangeProfileImageRequest, SadeceMotor.Shared.Models.Response<ChangeProfileImageResponse>>
{
    public async Task<SadeceMotor.Shared.Models.Response<ChangeProfileImageResponse>> Handle(ChangeProfileImageRequest request, CancellationToken cancellationToken)
    {
        var accountSpecification = new GetAccountByIdSpecification(request.AccountId);
        var account = accountRepository.Get(accountSpecification);
        
        if (account == null)
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);

        if (!request.File.FileIsImage())
        {
            throw new ImageFormatException(ErrorMessages.ImageFormatError);
        }
        
        var profileImage = await storage.UploadFileAsync($"accounts/{account.Id}", $"{account.FirstName.GenerateSlug()}-{account.LastName.GenerateSlug()}-{account.Id.ToString()}-{DateTime.UtcNow.Ticks}", request.File);
        
        account.ChangeProfileImage(profileImage);
        accountRepository.Update(account);
        await accountRepository.SaveAsync(cancellationToken);
        
        await bus.Publish(new SadeceMotor.Shared.Contracts.Identity.Accounts.AccountUpdatedEvent(account.Id), cancellationToken: cancellationToken);

        var result = mapper.Map<ChangeProfileImageResponse>(account);
        return new SadeceMotor.Shared.Models.Response<ChangeProfileImageResponse>(result);
    }
}