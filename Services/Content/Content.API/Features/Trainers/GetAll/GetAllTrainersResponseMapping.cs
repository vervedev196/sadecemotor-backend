using AutoMapper;
using Content.API.Data.Entities;
using SadeceMotor.Shared.Extensions;

namespace Content.API.Features.Trainers.GetAll;

public class GetAllTrainersResponseMapping : Profile
{
    public GetAllTrainersResponseMapping()
    {
        CreateMap<Trainer, GetAllTrainersResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TrainerId))
            .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl.ToAbsoluteUrl()))
            .ReverseMap();
    }
}