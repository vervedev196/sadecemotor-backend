using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Specifications.AuthorApplications;
using MediatR;

namespace Content.API.Features.AuthorApplications.BecomeAuthor;

public class BecomeAuthorRequestHandler(IAuthorApplicationRepository authorApplicationRepository) : IRequestHandler<BecomeAuthorRequest>
{
    public async Task Handle(BecomeAuthorRequest request, CancellationToken cancellationToken)
    {
        var getAuthorApplicationByEmailSpecification = new GetAuthorApplicationByEmailSpecification(request.Email);
        var authorApplication = authorApplicationRepository.Get(getAuthorApplicationByEmailSpecification);

        if (authorApplication == null)
        {
            authorApplication = new AuthorApplication(request.Email);
            authorApplicationRepository.Add(authorApplication);
            await authorApplicationRepository.SaveAsync(cancellationToken);
        }
    }
}