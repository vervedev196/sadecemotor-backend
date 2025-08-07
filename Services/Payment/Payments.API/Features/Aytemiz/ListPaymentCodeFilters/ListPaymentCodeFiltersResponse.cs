namespace Payments.API.Features.Aytemiz.ListPaymentCodeFilters;

public class ListPaymentCodeFiltersResponse
{
    public ListPaymentCodeFiltersResponse(List<PaymentCodeFilters> filters)
    {
        Filters = filters;
    }

    public List<PaymentCodeFilters> Filters { get; set; }
}

public class PaymentCodeFilters
{
    public PaymentCodeFilters(string code, string label)
    {
        Code = code;
        Label = label;
    }
    public string Code { get; set; }
    public string Label { get; set; }
}