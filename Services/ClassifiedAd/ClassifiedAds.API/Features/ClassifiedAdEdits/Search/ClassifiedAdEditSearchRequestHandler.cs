using AutoMapper;
using ClassifiedAds.API.Constants;
using ClassifiedAds.API.Exceptions;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.ClassifiedAdEdits;
using MediatR;
using Microsoft.IdentityModel.Tokens;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Search;

public class ClassifiedAdEditSearchRequestHandler(IClassifiedAdEditRepository classifiedAdEditRepository, IMapper mapper)
    : IRequestHandler<ClassifiedAdEditSearchRequest, PagedResponse<ClassifiedAdEditSearchResponse>>
{
    public async Task<PagedResponse<ClassifiedAdEditSearchResponse>> Handle(ClassifiedAdEditSearchRequest request, CancellationToken cancellationToken)
    {
        Guid? accountId = null;

        if (!request.SearchText.IsNullOrEmpty())
        { 
            var classifiedAdAccount = await IdentityGrpcClient.GetAccountsSummaryByEmailOrAccount(request.SearchText, cancellationToken);
            if (classifiedAdAccount != null && !string.IsNullOrEmpty(classifiedAdAccount.AccountId) && Guid.TryParse(classifiedAdAccount.AccountId, out var parsedAccountId))
            {
                accountId = parsedAccountId;
            }
        }
        
        if (!request.RoleName.Contains(RoleNames.SuperAdmin))
        {
            throw new ForbiddenException(ErrorMessages.Forbidden);
        }

        var pageIndex = request.PageIndex - 1;
        var specification = new GetAllClassifiedAdEditSpecification(accountId ,request.ChangeStatusType, pageIndex, request.PageSize, "ClassifiedAd");
        var records = classifiedAdEditRepository.GetAll(specification);
        var count = classifiedAdEditRepository.Count(specification);

        var ids = records.Select(a => a.ClassifiedAd.CustomerId).Distinct().ToList();
        var accounts = await IdentityGrpcClient.GetMultipleAccountByIds(ids, cancellationToken);
        var result = mapper.Map<List<ClassifiedAdEditSearchResponse>>(records);
        foreach (var classifiedAd in result)
        {
            var account = accounts.Accounts.ToList().Find(a => a.AccountId == classifiedAd.AccountId.ToString());
            if (account == null)
            {
                continue;
            }

            classifiedAd.Account = new ClassifiedAdEditSearchResponseAccount { AccountId = Guid.Parse(account.AccountId), UserName = account.UserName , Email = account.Email, FirstName = account.FirstName, LastName = account.LastName };
        }
        
        var response = new PagedResponse<ClassifiedAdEditSearchResponse>(result, count, request.PageIndex, request.PageSize);
        
        return await Task.FromResult(response);
    }
}