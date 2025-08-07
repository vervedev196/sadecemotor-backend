using AutoMapper;
using MediatR;
using Microsoft.IdentityModel.Tokens;
using Payments.Data.Relational.Interfaces;
using Payments.Data.Relational.Specifications.CartItems;
using Payments.Data.Relational.Specifications.Carts;
using Payments.Data.Relational.Specifications.Payments;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace Payments.API.Features.CMS.PaymentsList.GetBySearchAndFilter;

public class GetPaymentsBySearchAndFilterRequestHandler(
    IPaymentRepository paymentRepository,
    ICartItemRepository cartItemRepository,
    ICartRepository cartRepository,
    IMapper mapper)
    : IRequestHandler<GetPaymentsBySearchAndFilterRequest, PagedResponse<GetPaymentsBySearchAndFilterResponse>>
{
    public async Task<PagedResponse<GetPaymentsBySearchAndFilterResponse>> Handle(
        GetPaymentsBySearchAndFilterRequest request,
        CancellationToken cancellationToken)
    {

        List<Guid>? accountIds = null;
        List<Guid>? cartIds = null;

        if (!request.SearchTerm.IsNullOrEmpty())
        {
            
            if (request.SearchTerm?.All(char.IsDigit) == true)
            {
                var classifiedAd = await ClassifiedAdGrpcClient.GetClassifiedAdByNumber(int.Parse(request.SearchTerm), cancellationToken);
                var cartSpecification = new GetCartsByListingIdSpecification(Guid.Parse(classifiedAd.ClassifiedAdId));
                var carts = cartRepository.GetAll(cartSpecification);
                if (carts != null)
                {
                    cartIds = carts.Select(w => w.CartId).Distinct().ToList();
                }
            }
            else if (Guid.TryParse(request.SearchTerm, out var moduleItemId))
            {
                var cartSpecification = new GetCartsByListingIdSpecification(moduleItemId);
                var carts = cartRepository.GetAll(cartSpecification);
                if (carts != null)
                {
                    cartIds = carts.Select(w => w.CartId).Distinct().ToList();
                }
            }
            else
            {
                var paymentAccounts = await IdentityGrpcClient.GetAccountsBySearch(request.SearchTerm, cancellationToken);
                if (paymentAccounts != null)
                {
                    accountIds = paymentAccounts.Accounts.Select(a => Guid.Parse(a.AccountId)).ToList();
                }
            }
        }

        // En büyük sorun burada. Bu kod bloğu, bütün cart item'ları çekiyor ve productTypeId'ye göre filtreleme yapıyor.
        if (request.ProductTypeIds.IsNullOrEmpty() == false)
        {
            var cartItemByIdSpecification =
                new GetCartItemsByModuleItemIdSpecification(cartIds, request.ProductTypeIds, "Cart");
            var cartItemList = cartItemRepository.GetAll(cartItemByIdSpecification);
            if (cartItemList != null)
            {
                cartIds = cartItemList.Select(a => a.CartId).Distinct().ToList();
            }
        }

        var searchPaymentsSpecification = new SearchPaymentsSpecification(accountIds, cartIds,
            request.TransactionType,
            request.StartDate, request.EndDate, request.PageIndex - 1, request.PageSize, "Cart", "Cart.CartItems");

        var records = paymentRepository.GetAll(searchPaymentsSpecification);
        var count = paymentRepository.Count(searchPaymentsSpecification);

        var ids = records.Select(a => Guid.Parse(a.CustomerId.ToString())).ToList();
        var accounts = await IdentityGrpcClient.GetMultipleAccountByIds(ids, cancellationToken);
        var result = mapper.Map<List<GetPaymentsBySearchAndFilterResponse>>(records);

        foreach (var payment in result)
        {
            var account = accounts.Accounts.ToList().Find(a => a.AccountId == payment.AccountId.ToString());
            if (account == null)
            {
                continue;
            }

            payment.Account = new GetPaymentsBySearchAndFilterResponseAccount
            {
                AccountId = Guid.Parse(account.AccountId),
                UserName = account.UserName,
                Email = account.Email,
                FirstName = account.FirstName,
                LastName = account.LastName
            };
        }

        var response = new PagedResponse<GetPaymentsBySearchAndFilterResponse>(result, count, request.PageIndex,
            request.PageSize);

        return await Task.FromResult(response);
    }
}