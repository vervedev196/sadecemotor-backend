using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.AuthorApplications;
using MediatR;

namespace Content.API.Features.AuthorApplications.ChangeStatus;

public class ChangeBecomeAuthorStatusHandler(IAuthorApplicationRepository authorApplicationRepository) : IRequestHandler<ChangeBecomeAuthorStatus>
{
    public async Task Handle(ChangeBecomeAuthorStatus request, CancellationToken cancellationToken)
    {
        var authorApplicationSpecification = new GetAuthorApplicationByEmailSpecification(request.Email);
        var authorApplication = authorApplicationRepository.Get(authorApplicationSpecification);

        if (authorApplication == null)
        {
            throw new AuthorApplicationNotFoundException(ErrorMessages.AuthorApplicationNotFound);
        }
        
        authorApplication.SetStatus(request.Status, request.ModifiedBy);
        authorApplicationRepository.Update(authorApplication);
        await authorApplicationRepository.SaveAsync(cancellationToken);
    }
}