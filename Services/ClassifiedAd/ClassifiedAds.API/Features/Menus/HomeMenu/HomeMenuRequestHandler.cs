using ClassifiedAds.Data.Relational.Enums;
using ClassifiedAds.Data.Relational.Interfaces;
using ClassifiedAds.Data.Relational.Specifications.Categories;
using ClassifiedAds.Data.Relational.Specifications.Menus;
using MassTransit.Clients;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;

namespace ClassifiedAds.API.Features.Menus.HomeMenu;

public class HomeMenuRequestHandler(IMenuRepository menuRepository) : IRequestHandler<HomeMenuRequest, Response<HomeMenuResponse>>
{
    public Task<Response<HomeMenuResponse>> Handle(HomeMenuRequest request, CancellationToken cancellationToken)
    {
        var resultData = new HomeMenuResponse()
        {
            HeaderMenuItems = new List<MenuItem>(),
            HeaderCategoryItems = new List<MenuItem>(),
            FooterMenuItems = new List<MenuItem>(),
        };
        
        var menusSpecification = new GetMenuByModuleSpecification(MenuModuleType.ClassifiedAdHome);
        var menus = menuRepository.GetAll(menusSpecification).ToList();

        resultData.HeaderMenuItems= menus.Where(w => w.MenuPosition == MenuPositionType.HeaderCategory).OrderBy(o => o.Order)
                .Select(s => new MenuItem()
                {
                    Name = s.Name,
                    Slug = s.Url,
                    Children = s.MenuItems.OrderByDescending(o => o.RelationCount).Select(b => new MenuItem()
                    {
                        Name = b.Name,
                        Slug = b.Url,
                    }).ToList()
                }).ToList();
            
        resultData.HeaderCategoryItems = menus.Where(w => w.MenuPosition == MenuPositionType.HeaderIconCategory).FirstOrDefault().MenuItems
                .OrderByDescending(o => o.RelationCount).Select(s => new MenuItem()
                {
                    Name = s.Name,
                    Slug = s.Url,
                    ImageUrl = s.ImageUrl.ToAbsoluteUrl(),
                }).ToList();
        
        resultData.FooterMenuItems = menus.Where(w => w.MenuPosition == MenuPositionType.FooterMenuGroup)
                .Select(s => new MenuItem()
                {
                    Name = s.Name,
                    //Slug = s.Url,
                    Children = s.MenuItems.OrderByDescending(o => o.RelationCount).Select(b => new MenuItem()
                    {
                        Name = b.Name,
                        Slug = b.Url,
                    }).ToList()
                }).ToList();
        
        var response = new Response<HomeMenuResponse>(resultData);
        return Task.FromResult(response);
    }
}