using MediatR;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.BlogCategories.GetAll;

public class GetAllBlogCategoriesRequest() : IRequest<Response<List<GetAllBlogCategoriesResponse>>>
{
}