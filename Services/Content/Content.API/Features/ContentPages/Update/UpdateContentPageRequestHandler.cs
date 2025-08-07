using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Features.ContentPages.Create;
using Content.API.Specifications.ContentPages;
using MediatR;

namespace Content.API.Features.ContentPages.Update;

public class UpdateContentPageRequestHandler(IContentPageRepository contentPageRepository) : IRequestHandler<UpdateContentPageRequest>
{
    public async Task Handle(UpdateContentPageRequest request, CancellationToken cancellationToken)
    {
        var getContentPageByIdRequest = new GetContentPageByContentPageIdSpecification(request.ContentPageId);
        var contentPage = contentPageRepository.Get(getContentPageByIdRequest);

        if (contentPage == null)
        {
            throw new ContentPageNotFoundException(ErrorMessages.ContentPageFound);
        }

        contentPage.Update(request.Status, request.ShortDescription, request.Title, request.LongDesription, request.Slug, request.ModifiedBy);
        contentPageRepository.Update(contentPage);
        await contentPageRepository.SaveAsync(cancellationToken);
    }
}