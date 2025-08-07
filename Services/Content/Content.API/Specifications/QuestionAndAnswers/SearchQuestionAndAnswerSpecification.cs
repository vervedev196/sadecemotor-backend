using Content.API.Data.Entities;
using Content.API.Enums;
using LinqKit;
using Microsoft.EntityFrameworkCore;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Specifications.QuestionAndAnswers;

public sealed class SearchQuestionAndAnswerSpecification : BaseSpecification<QuestionAndAnswer>
{
    public SearchQuestionAndAnswerSpecification(string? searchTerm, QuestionAnswerStatusType? status, QuestionAnswerModuleType? moduleType, int? order, int pageIndex, int pageSize)
    {
        Criteria = PredicateBuilder.New<QuestionAndAnswer>(true);

        if (!string.IsNullOrEmpty(searchTerm))
        {
            Criteria = Criteria.And(answer => EF.Functions.ILike(answer.Question, $"%{searchTerm}%") || EF.Functions.ILike(answer.Answer, $"%{searchTerm}%"));
        }

        if (status.HasValue)
        {
            Criteria = Criteria.And(answer => answer.Status == status);
        }
        
        if (moduleType.HasValue)
        {
            Criteria = Criteria.And(answer => answer.ModuleType == moduleType);
        }
        
        if (order.HasValue)
        {
            Criteria = Criteria.And(answer => answer.ListingOrder == order);
        }

        ApplyPaging(pageIndex, pageSize);
        ApplyNoTrack(true);
        ApplyOrderByDescending(answer => answer.ListingOrder);
    }
}