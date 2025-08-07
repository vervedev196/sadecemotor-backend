using Content.API.Data.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Trainers;

public sealed class GetTrainerByIdSpecification : BaseSpecification<Trainer>
{
    public GetTrainerByIdSpecification(Guid trainerId, params string[] includes)
    {
        Criteria = trainer => trainer.TrainerId == trainerId;

        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}