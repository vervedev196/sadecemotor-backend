using AutoMapper;
using Payments.API.Services.HangiKredi;

namespace Payments.API.Features.HangiKredi.InstallmentsByAmount;

public class CreditInstallmentByAmountResponseMapping : Profile
{
    public CreditInstallmentByAmountResponseMapping() => CreateMap<HangiKrediResponse, CreditInstallmentByAmountResponse>();
}
