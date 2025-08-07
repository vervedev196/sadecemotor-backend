using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Content.API.Features.Persons.Create;

public class CreatePersonRequestHandler(IStorage storage, IPersonRepository personRepository)
    : IRequestHandler<CreatePersonRequest>
{
    public async Task Handle(CreatePersonRequest request, CancellationToken cancellationToken)
    {
        if (!request.Image.FileIsImage())
        {
            throw new ImageFormatException(ErrorMessages.ImageFormatError);
        }
        
        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync("academy/trainers", $"{request.Name.GenerateSlug()}-{request.Surname.GenerateSlug()}", request.Image)
            : string.Empty;

        var person = new Person
            (request.Name, request.Surname, request.Email, request.PhoneNumber, imageUrl, request.CreatedBy);
        
        personRepository.Add(person);
        await personRepository.SaveAsync(cancellationToken);
    }
}