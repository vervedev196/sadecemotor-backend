using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Trainers;
using MediatR;

namespace Content.API.Features.Trainers.DeleteImage;

public class DeleteTrainerImageRequestHandler(ITrainerRepository trainerRepository) : IRequestHandler<DeleteTrainerImageRequest>
{
    public async Task Handle(DeleteTrainerImageRequest request, CancellationToken cancellationToken)
    {
        var getTrainerByIdSpecification = new GetTrainerByIdSpecification(request.TrainerId);
        var trainer = trainerRepository.Get(getTrainerByIdSpecification);

        if (trainer == null)
        {
            throw new TrainerNotFoundException(ErrorMessages.TrainerNotFound);
        }

        trainer.SetImageUrl(string.Empty, request.ModifiedBy);
        trainerRepository.Update(trainer);
        await trainerRepository.SaveAsync(cancellationToken);
    }
}