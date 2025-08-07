using Content.API.Enums;

namespace Content.API.Features.Sliders.GetAllSliderByPosition;

public class GetAllSliderByPositionResponse
{
    public Guid SliderId { get; set; }
    public SliderPosition SliderPosition { get; set; }
    public string ImageUrl { get; set; }
    public string Title { get; set; }
    public string MobileImageUrl { get; set; }
    public string Url { get; set; }
    public int Order { get; set; }
}