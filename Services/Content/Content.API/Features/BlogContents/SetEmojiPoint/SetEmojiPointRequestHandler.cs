using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.BlogContents;
using MediatR;

namespace Content.API.Features.BlogContents.SetEmojiPoint;

public class SetEmojiPointRequestHandler(
    IBlogContentRepository blogContentRepository,
    IBlogContentReactionRepository blogContentReactionRepository) : IRequestHandler<SetEmojiPointRequest>
{
    public async Task Handle(SetEmojiPointRequest request, CancellationToken cancellationToken)
    {
        var blogContentSpecification = new GetBlogContentByIdSpecification(request.BlogContentId, null);
        var blogContent = blogContentRepository.Get(blogContentSpecification);
        if (blogContent == null)
        {
            throw new BlogContentNotFoundException(ErrorMessages.BlogCategoryNotFound);
        }

        var getBlogContentReactionIfSelectedSpecification =
            new GetBlogContentReactionIfSelectedSpecification(request.BlogContentId, request.AccountId);
        var blogContentReaction = blogContentReactionRepository.Get(getBlogContentReactionIfSelectedSpecification);
        
        if (blogContentReaction == null)
        {
            blogContentReaction =
                new BlogContentReaction(request.BlogContentId, request.AccountId, request.ReactionType);

            blogContentReactionRepository.Add(blogContentReaction);
        }
        else if (blogContentReaction.ReactionType == request.ReactionType)
        {
            throw new BlogContentReactionAlreadySelectedException(ErrorMessages.BlogContentReactionAlreadySelected);
        }
        else
        {
            blogContent.RemoveEmojiPoint(blogContentReaction.ReactionType);

            blogContentReaction.UpdateReaction(request.ReactionType);
            blogContentReactionRepository.Update(blogContentReaction);
        }
        
        blogContent.SetEmojiPoint(request.ReactionType);
        blogContentRepository.Update(blogContent);
        await blogContentRepository.SaveAsync(cancellationToken);
    }
}