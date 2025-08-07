using AutoMapper;
using Payments.API.Services.HangiKredi;

namespace Payments.API.Features.HangiKredi.CreditTypes;

public class CreditTypeResponseMapping : Profile
{
    public CreditTypeResponseMapping() => CreateMap<HangiKrediResponse, CreditTypeResponse>();
}