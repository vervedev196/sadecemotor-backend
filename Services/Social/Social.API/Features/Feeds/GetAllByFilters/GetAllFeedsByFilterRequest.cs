using FluentValidation;
using MediatR;
using SadeceMotor.Shared.Models;
using Social.Data.ElasticSearch.Entities;

namespace Social.API.Features.Feeds.GetAllByFilters;

public class GetAllFeedsByFilterRequest(Guid accountId, string? keyword, ElasticPostFilterType? postFilterType, int pageIndex, int pageSize)
    : IRequest<PagedResponse<GetAllFeedsByFilterResponse>>
{
    public Guid AccountId { get; } = accountId;
    public string? Keyword { get; } = keyword;
    public ElasticPostFilterType? PostFilterType { get; } = postFilterType;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}

public class GetAllFeedsByFilterRequestValidator : AbstractValidator<GetAllFeedsByFilterRequest>
{
    public GetAllFeedsByFilterRequestValidator()
    {
        RuleFor(request => request.PostFilterType).IsInEnum().When(request => request.PostFilterType != null);
        RuleFor(request => request.PageIndex).GreaterThanOrEqualTo(1);
        RuleFor(request => request.PageSize).GreaterThanOrEqualTo(1).LessThanOrEqualTo(100);
    }
}