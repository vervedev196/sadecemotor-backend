using AutoMapper;
using SadeceMotor.Shared.Services.Aytemiz.RequestModels;
using SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

namespace Identity.API.Features.Aytemiz.RegisterAytemizCustomer;

public class RegisterAytemizCustomerMapping : Profile
{
    public RegisterAytemizCustomerMapping()
    {
        CreateMap<RegisterAytemizCustomerRequest, CreateMobilePaymentCustomer>();

        CreateMap<CreateMobilePaymentCustomerResponse, RegisterAytemizCustomerResponse>();
    }
}