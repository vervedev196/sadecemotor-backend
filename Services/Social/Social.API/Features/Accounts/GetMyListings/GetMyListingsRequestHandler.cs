using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;
using Social.API.Constants;
using Social.API.Exceptions;

namespace Social.API.Features.Accounts.GetMyListings;

public class GetMyListingsRequestHandler : IRequestHandler<GetMyListingsRequest, Response<List<GetMyListingsResponse>>>
{
    public async Task<Response<List<GetMyListingsResponse>>> Handle(GetMyListingsRequest request, CancellationToken cancellationToken)
    {
        var classifiedAds = await ClassifiedAdGrpcClient.GetAccountClassifiedAds(request.AccountId, cancellationToken: cancellationToken);

        if (classifiedAds == null)
        {
            throw new AccountClassifiedsNotFoundException(ErrorMessages.AccountListingsNotFound);
        }

        var result = classifiedAds.ClassifiedAds.Select(classified => new GetMyListingsResponse
        {
            Id = Guid.Parse(classified.ClassifiedAdId),
            Title = classified.Title,
            ClassifiedAdNumber = classified.ClassifiedAdNumber,
            Price = classified.Price,
            Currency = classified.Currency,
            Images = classified.Images.Select(image =>image.ToAbsoluteUrl()).ToList(),
            Tags = classified.Tags.ToList(),
            Url = classified.Url,
            Slug = classified.Slug
        }).ToList();
        var response = new Response<List<GetMyListingsResponse>>(result);
        return response;
    }
}