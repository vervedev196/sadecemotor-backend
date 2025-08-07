using Identity.Data.Relational.ValueObjects;
using MediatR;
using SadeceMotor.Shared.Models;

namespace Identity.API.Features.Notifications.GetAll;

public class GetAllNotificationsRequestHandler : IRequestHandler<GetAllNotificationsRequest, PagedResponse<GetAllNotificationsResponse>>
{
    public Task<PagedResponse<GetAllNotificationsResponse>> Handle(GetAllNotificationsRequest request, CancellationToken cancellationToken)
    {
        var result = new List<GetAllNotificationsResponse>
        {
            new()
            {
                Title = "Favori İlanınızın Fiyatı Düştü.",
                OccurredOn = DateTime.Parse("2024-02-08 12:00:00"),
                Listing = new GetAllNotificationsClassified()
                {
                    Title = "KTM 125 SX",
                    Description = "Merhabalar Mehmet Yılmaz,\nFavorilere eklediğiniz ilanın fiyatı düştü.",
                    ImageUrl = "https://sm-web.momentup.com/_next/image?url=%2Fitem-detail-1.png&w=1920&q=75",
                    Before = new Money(254000.00m),
                    After = new Money(250000.00m),
                    Tags = new List<string> { "2012", "690CC", "16.OOkm" },
                    Location = "İstanbul",
                    ClassifiedAdNumber = 1100045948,
                    ClassifiedAdCreatedAt = DateTime.Parse("2022-09-24 12:10:00"),
                }
            },
            new()
            {
                Title = "Favori İlanınızın Fiyatı Düştü.",
                OccurredOn = DateTime.Parse("2024-02-08 12:00:00"),
            },
            new()
            {
                Title = "İlan İçeriğiniz Uygun Olmadığı için, İlan Yayına Alınamadı.",
                OccurredOn = DateTime.Parse("2024-02-08 12:00:00"),
            },
            new()
            {
                Title = "Favori İlanınızın Fiyatı Düştü.",
                OccurredOn = DateTime.Parse("2024-02-08 12:00:00"),
            },
            new()
            {
                Title = "İlanınız Yayına Alındı.",
                OccurredOn = DateTime.Parse("2024-02-08 12:00:00"),
            },
        };
        var response = new PagedResponse<GetAllNotificationsResponse>(result, result.Count, request.PageIndex, request.PageSize);
        return Task.FromResult(response);
    }
}