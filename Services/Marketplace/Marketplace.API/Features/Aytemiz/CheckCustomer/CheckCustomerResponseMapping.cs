using AutoMapper;
using SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

namespace Marketplace.API.Features.Aytemiz.CheckCustomer;

public class CheckCustomerResponseMapping : Profile
{
    public CheckCustomerResponseMapping()
    {
        CreateMap<GetMobilePaymentCustomerResponse, CheckCustomerResponse>()
            .ForMember(dest => dest.RegistrationDate,src=>src.MapFrom(src=> DateTime.Parse(src.RegistrationDate)));
    }
}