using AutoMapper;
using SadeceMotor.Shared.Services.MsuPayment.ResponseModels;

namespace Payments.API.Features.Aytemiz.SessionToken;

public class AytemizSessionTokenResponseMapping : Profile
{
    public AytemizSessionTokenResponseMapping() => CreateMap<SessionTokenResponse, AytemizSessionTokenResponse>();
}