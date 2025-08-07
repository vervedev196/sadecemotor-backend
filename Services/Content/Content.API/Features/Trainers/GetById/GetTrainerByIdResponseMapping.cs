using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.Trainers.GetById;

public class GetTrainerByIdResponseMapping : Profile
{
    public GetTrainerByIdResponseMapping()
    {
        CreateMap<Trainer, GetTrainerByIdResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TrainerId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}