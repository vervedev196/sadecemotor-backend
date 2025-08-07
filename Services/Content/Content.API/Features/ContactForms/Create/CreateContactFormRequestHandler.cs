using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using MassTransit;
using MediatR;
using Newtonsoft.Json;
using SadeceMotor.Shared.Contracts.Emails;
using SadeceMotor.Shared.Enums;
using SadeceMotor.Shared.Services;

namespace Content.API.Features.ContactForms.Create;

public class CreateContactFormRequestHandler(IContactFormRepository contactFormRepository, IBus bus, IGoogleReCaptchaService googleReCaptchaService) : IRequestHandler<CreateContactFormRequest>
{
    public async Task Handle(CreateContactFormRequest request, CancellationToken cancellationToken)
    {
        await googleReCaptchaService.GoogleReCaptchaCheck(request.ReCaptchaToken, "form", 0.5);

        AccountType? accountType = null;
        if (request.AccountId.HasValue && request.AccountId.Value != Guid.Empty)
        {
            var account = await IdentityGrpcClient.GetAccountById(request.AccountId.Value, cancellationToken);
            if (account == null || string.IsNullOrEmpty(account.AccountId))
            {
                throw new AccountNotFoundException(ErrorMessages.AccountNotFound);
            }

            request.Name = account.FirstName;
            request.Surname = account.LastName;
            request.Email = account.Email;
            request.Phone = account.Phone;
            accountType = (AccountType) Enum.Parse(typeof(AccountType), account.AccountType);
        }

        var contactForm = new ContactForm(request.AccountId, accountType, request.Type ,request.Name, request.Surname, request.Email, request.Phone, request.Title, request.Description);
        contactFormRepository.Add(contactForm);

        await contactFormRepository.SaveAsync(cancellationToken);

        if (request.Type == ContactFormType.AdvertisingPartnership)
        {
            await bus.Publish(new EmailSendEvent("info@sadecemotor.com", request.Title, GenerateContactFormEmailBody(request)), cancellationToken);
        }
        else
        {
            await bus.Publish(new EmailSendEvent("destek@sadecemotor.com", request.Title, GenerateContactFormEmailBody(request)), cancellationToken);

        }
    }
    public string GenerateContactFormEmailBody(CreateContactFormRequest request)
    {
        var typeDescription = request.Type.ToString();

        var htmlBody = $@"
            <html>
            <body>
                <h2>Yeni İletişim Formu</h2>
                <p><strong>Başlık:</strong> {request.Title}</p>
                <p><strong>Açıklama:</strong> {request.Description}</p>
                <p><strong>Tür:</strong> {typeDescription}</p>
                <p><strong>Ad:</strong> {request.Name}</p>
                <p><strong>Soyad:</strong> {request.Surname}</p>
                <p><strong>E-posta:</strong> {request.Email}</p>
                <p><strong>Telefon:</strong> {request.Phone}</p>
            </body>
            </html>";

        return htmlBody;
    }
}