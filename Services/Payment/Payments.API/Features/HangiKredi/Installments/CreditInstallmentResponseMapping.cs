using AutoMapper;
using Payments.API.Services.HangiKredi;

namespace Payments.API.Features.HangiKredi.Installments;

public class CreditInstallmentResponseMapping : Profile
{
    public CreditInstallmentResponseMapping() => CreateMap<HangiKrediResponse, CreditInstallmentResponse>();
}