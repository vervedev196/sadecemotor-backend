using System.Text;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.AccountCourses;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Notification;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Resolvers;
using SadeceMotor.Shared.Services;

namespace Content.API.Features.CourseAccounts.ActivateCourseAccountPayment;

public class ActivateCourseAccountPaymentRequestHandler(
    ICourseAccountRepository courseAccountRepository,
    ICertificateRepository certificateRepository,
    IStorage storage,
    IBus bus) : IRequestHandler<ActivateCourseAccountPaymentRequest>
{
    public async Task Handle(ActivateCourseAccountPaymentRequest request, CancellationToken cancellationToken)
    {
        var accountCourseSpecification = new GetPaymentPendingCourseAccountSpecification(request.AccountId, request.CourseId, "Course", "Course.Trainer");
        var courseAccount = courseAccountRepository.Get(accountCourseSpecification);

        if (courseAccount == null)
            throw new CourseAccountNotFoundException(ErrorMessages.CourseAccountNotFound);

        courseAccount.SetPayment(request.PaymentId, "Payment");
        courseAccountRepository.Update(courseAccount);
        await courseAccountRepository.SaveAsync(cancellationToken);

        if (courseAccount.Course.IsCertificated)
        {
            var account = await IdentityGrpcClient.GetAccountById(courseAccount.AccountId);
            var course = courseAccount.Course;
            var image = await CertificateResolver.CreateCertificateStreamAsync(
                course.Title,
                account.FirstName + " " + account.LastName,
                course.Trainer.Name + " " + course.Trainer.Surname,
                course.Trainer.Title
            );

            var fileName = $"{account.AccountId}-{DateTime.UtcNow.Ticks}.webp";

            var certificateUrl = await storage.UploadFileAsync($"academy/certificate/certificates/{course.CourseId}", fileName, "images/webp", image);

            var certificate = new Certificate
            (
                course.CourseId,
                Guid.Parse(account.AccountId),
                course.StartDate?.AddDays(2) ?? DateTime.UtcNow.AddDays(2),
                certificateUrl
            );
            certificateRepository.Add(certificate);
            await certificateRepository.SaveAsync(cancellationToken);

            var trainer = course.Trainer;
            if (trainer != null)
            {
                var emailBody = new StringBuilder();
                emailBody.Append($"Merhaba {trainer.Name} {trainer.Surname},<br>");
                emailBody.Append($"<br>");
                emailBody.Append($"{account.FirstName} {account.LastName} {course.Title} Sertifikalı eğitimi satın aldı.<br>");
                emailBody.Append($"-------------------------------------------------<br>");
                emailBody.Append($"İsim: {account.FirstName}<br>");
                emailBody.Append($"Soyisim: {account.LastName}<br>");
                emailBody.Append($"Email: {account.Email}<br>");
                emailBody.Append($"-------------------------------------------------<br>");

                await bus.Publish(new EmailNotificationEvent(trainer.Email, "Sertifikalı Eğitim Satın Alındı", emailBody.ToString()));
            }
        }
    }
}