using System.ComponentModel;

namespace Payments.API.Features.Aytemiz.ListPaymentCodeFilters;

public enum ListPaymentCodeFilters
{
    All,
    LastMonth,
    LastThreeMonths,
    LastSixMonths
}