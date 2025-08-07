namespace ClassifiedAds.API.Features.Brands.GetById;

public class GetBrandByIdResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }

    public List<GetBrandByIdModel> Models { get; set; }
}

public class GetBrandByIdModel
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string ImageUrl { get; set; }
}