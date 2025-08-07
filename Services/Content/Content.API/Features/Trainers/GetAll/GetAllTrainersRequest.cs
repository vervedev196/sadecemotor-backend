using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Trainers.GetAll;

public class GetAllTrainersRequest(int pageIndex = 1, int pageSize = 10) : IRequest<PagedResponse<GetAllTrainersResponse>>
{
    public int PageIndex { get; } = pageIndex;
    public int PageSize { get; } = pageSize;
}