using MediatR;

namespace Payments.API.Features.Aytemiz.ListPaymentCodeFilters;

public class ListPaymentCodeFiltersRequestHandler : IRequestHandler<ListPaymentCodeFiltersRequest, ListPaymentCodeFiltersResponse>
{
    public Task<ListPaymentCodeFiltersResponse> Handle(ListPaymentCodeFiltersRequest request, CancellationToken cancellationToken)
    {
        var responseList = new List<PaymentCodeFilters>
        {
            new(ListPaymentCodeFilters.All.ToString(),"Tümü"),
            new(ListPaymentCodeFilters.LastMonth.ToString(),"Bu Ay"),
            new(ListPaymentCodeFilters.LastThreeMonths.ToString(),"Son 3 Ay"),
            new(ListPaymentCodeFilters.LastSixMonths.ToString(),"Son 6 Ay"),
        };
        
        return Task.FromResult(new ListPaymentCodeFiltersResponse(responseList));
    }
}