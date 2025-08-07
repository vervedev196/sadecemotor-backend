using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Trainers;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Content.API.Features.Trainers.Update;

public class UpdateTrainerRequestHandler(ITrainerRepository trainerRepository, IStorage storage) : IRequestHandler<UpdateTrainerRequest>
{
    public async Task Handle(UpdateTrainerRequest request, CancellationToken cancellationToken)
    {
        var getTrainerByIdSpecification = new GetTrainerByIdSpecification(request.TrainerId);
        var trainer = trainerRepository.Get(getTrainerByIdSpecification);

        if (trainer == null)
        {
            throw new TrainerNotFoundException(ErrorMessages.TrainerNotFound);
        }

        if (request.Image != null && !request.Image.FileIsImage())
        {
            throw new ImageFormatException(ErrorMessages.ImageFormatError);
        }
        
        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync("academy/trainers", $"{request.Name.GenerateSlug()}-{request.Surname.GenerateSlug()}-{DateTime.UtcNow.Ticks}", request.Image)
            : trainer.ImageUrl;

        trainer.Update(request.Title, request.Name, request.Surname, imageUrl, request.PhoneNumber, request.Email, request.ModifiedBy);

        trainerRepository.Update(trainer);
        await trainerRepository.SaveAsync(cancellationToken);
    }
}