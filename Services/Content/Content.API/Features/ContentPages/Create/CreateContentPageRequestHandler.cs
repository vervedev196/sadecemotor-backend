using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using MediatR;

namespace Content.API.Features.ContentPages.Create;

public class CreateContentPageRequestHandler(IContentPageRepository contentPageRepository) : IRequestHandler<CreateContentPageRequest>
{
    public async Task Handle(CreateContentPageRequest request, CancellationToken cancellationToken)
    {
        var newContentPage = new ContentPage(request.PageType, request.Status, request.Title, request.ShortDescription, request.LongDesription, request.Slug,  request.CreatedBy);
        contentPageRepository.Add(newContentPage);
        await contentPageRepository.SaveAsync(cancellationToken);
    }
}