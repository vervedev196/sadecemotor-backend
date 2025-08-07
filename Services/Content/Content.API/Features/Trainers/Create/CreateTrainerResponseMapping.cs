using AutoMapper;
using Content.API.Data.Entities;

namespace Content.API.Features.Trainers.Create;

public class CreateTrainerResponseMapping : Profile
{
    public CreateTrainerResponseMapping()
    {
        CreateMap<Trainer, CreateTrainerResponse>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.TrainerId))
            .ReverseMap();
    }
}