using AutoMapper;
using SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

namespace Identity.API.Features.Aytemiz.CheckAytemizCustomer;

public class CheckAytemizCustomerMapping : Profile
{
    public CheckAytemizCustomerMapping()
    {
        CreateMap<GetMobilePaymentCustomerResponse, CheckAytemizCustomerResponse>();
    }
}