using MediatR;
using SadeceMotor.Shared.Constants;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.CourseAccounts.CreateForPayment;

//Service API Don't Use For Front-end
public class CreateCourseAccountForPaymentRequest : IRequest<Response<CreateCourseAccountForPaymentResponse>>
{
    public Guid AccountId { get; set; }
    public Guid CourseId { get; set; }
}