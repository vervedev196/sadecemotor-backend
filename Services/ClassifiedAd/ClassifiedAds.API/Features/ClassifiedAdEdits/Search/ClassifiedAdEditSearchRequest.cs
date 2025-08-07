using ClassifiedAds.Data.Relational.Enums;
using MediatR;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.ClassifiedAdEdits.Search;

public class ClassifiedAdEditSearchRequest(string searchText ,string roleName, ClassifiedAdChangeStatusType changeStatusType = ClassifiedAdChangeStatusType.WaitingForReview, int pageIndex = 1, int pageSize = 10)
    : IRequest<PagedResponse<ClassifiedAdEditSearchResponse>>
{
    public string SearchText { get; } = searchText;
    public ClassifiedAdChangeStatusType ChangeStatusType { get; } = changeStatusType;
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
    public string RoleName { get; } = roleName;
}