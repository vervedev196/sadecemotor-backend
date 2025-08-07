using AutoMapper;
using SadeceMotor.Shared.Services.MsuPayment.ResponseModels;

namespace Payments.API.Features.Aytemiz.QueryCard;

public class AytemizQueryCardResponseMapping : Profile
{
    public AytemizQueryCardResponseMapping() => CreateMap<QueryCardResponse, AytemizQueryCardResponse>();
}