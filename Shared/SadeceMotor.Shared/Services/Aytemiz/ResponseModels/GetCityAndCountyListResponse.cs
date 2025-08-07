using Newtonsoft.Json;

namespace SadeceMotor.Shared.Services.Aytemiz.ResponseModels;

public class GetCityAndCountyListResponse : AytemizServiceResponse
{
    public List<CountyDetailList> CountyDetailList { get; set; }
}

public class CountyDetailList 
{
    public string CityCode { get; set; }
    public string CityName { get; set; }
    public string CountyCode { get; set; }
    public string CountyName { get; set; }
}