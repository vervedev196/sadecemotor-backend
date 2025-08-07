using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Trainers.Create;

public class CreateTrainerRequestHandler(ITrainerRepository trainerRepository, IStorage storage, IMapper mapper) : IRequestHandler<CreateTrainerRequest, Response<CreateTrainerResponse>>
{
    public async Task<Response<CreateTrainerResponse>> Handle(CreateTrainerRequest request, CancellationToken cancellationToken)
    {
        if (!request.Image.FileIsImage())
        {
            throw new ImageFormatException(ErrorMessages.ImageFormatError);
        }
        
        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync("academy/trainers", $"{request.Name.GenerateSlug()}-{request.Surname.GenerateSlug()}", request.Image)
            : string.Empty;
        var trainer = new Trainer(request.Title, request.Name, request.Surname, request.Email, request.PhoneNumber, imageUrl, request.CreatedBy);

        trainerRepository.Add(trainer);
        await trainerRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateTrainerResponse>(trainer);
        var response = new Response<CreateTrainerResponse>(result);

        return response;
    }
}