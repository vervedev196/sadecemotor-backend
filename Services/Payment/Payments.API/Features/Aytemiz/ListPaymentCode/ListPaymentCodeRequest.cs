using MediatR;
using SadeceMotor.Shared.Models;

namespace Payments.API.Features.Aytemiz.ListPaymentCode;

public class ListPaymentCodeRequest(Guid accountId, ListPaymentCodeFilters.ListPaymentCodeFilters filter) : IRequest<Response<ListPaymentCodeResponse>>
{
    public Guid AccountId { get; set; } = accountId;
    public ListPaymentCodeFilters.ListPaymentCodeFilters Filter { get; set; } = filter;
}