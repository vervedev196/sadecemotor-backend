using AutoMapper;
using SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

namespace Payments.API.Features.Aytemiz.ListPaymentCode;

public class ListPaymentCodeResponseResponseMapping : Profile
{
    public ListPaymentCodeResponseResponseMapping()
    {
        CreateMap<ListMobilePaymentCodesResponse, ListPaymentCodeResponse>()
            .ForMember(a=>a.PaymentCodes,src=>src.MapFrom(s=>s.PaymentCodeList));
        
        CreateMap<PaymentCodeList, PaymentCodeResponse>()
            .ForMember(a=>a.PaymentCodeStatus,src=>src.MapFrom(s=> (AytemizPaymentCodeStatus)s.PaymentCodeStatus));
        
        
    }
}