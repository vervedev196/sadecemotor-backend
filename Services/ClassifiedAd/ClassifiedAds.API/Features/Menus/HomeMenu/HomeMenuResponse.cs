namespace ClassifiedAds.API.Features.Menus.HomeMenu;

public class HomeMenuResponse
{
    public List<MenuItem> HeaderMenuItems { get; set; }
    public List<MenuItem> HeaderCategoryItems { get; set; }
    public List<MenuItem> FooterMenuItems { get; set; }
}

public class MenuItem
{
    public string Name { get; set; }
    public string Slug { get; set; }
    public string ImageUrl { get; set; }
    public List<MenuItem> Children { get; set; }
}