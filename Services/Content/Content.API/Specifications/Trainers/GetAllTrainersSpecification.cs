using Content.API.Data.Entities;
using LinqKit;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.Trainers;

public sealed class GetAllTrainersSpecification : BaseSpecification<Trainer>
{
    public GetAllTrainersSpecification(int pageIndex, int pageSize, params string[] includes)
    {
        Criteria = PredicateBuilder.New<Trainer>(true);

        ApplyPaging(pageIndex, pageSize);
        ApplyOrderBy(trainer => trainer.Name);
        ApplyNoTrack(true);
        foreach (var include in includes)
        {
            AddInclude(include);
        }
    }
}