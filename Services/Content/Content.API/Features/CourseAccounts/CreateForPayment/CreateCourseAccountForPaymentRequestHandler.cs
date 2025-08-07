using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.AccountCourses;
using Content.API.Specifications.Courses;
using MediatR;
using SadeceMotor.Shared.Models;
using SadeceMotor.Shared.Services;

namespace Content.API.Features.CourseAccounts.CreateForPayment;

public class CreateCourseAccountForPaymentRequestHandler(ICourseRepository courseRepository, ICourseAccountRepository courseAccountRepository)
    : IRequestHandler<CreateCourseAccountForPaymentRequest, Response<CreateCourseAccountForPaymentResponse>>
{
    public async Task<Response<CreateCourseAccountForPaymentResponse>> Handle(CreateCourseAccountForPaymentRequest request, CancellationToken cancellationToken)
    {
        var getCourseSpecification = new GetCourseByIdSpecification(request.CourseId);
        var course = courseRepository.Get(getCourseSpecification);

        if (course == null)
            throw new CourseNotFoundException(ErrorMessages.CourseNotFound);

        var account = await IdentityGrpcClient.GetAccountById(request.AccountId, cancellationToken);

        if (account == null)
            throw new AccountNotFoundException(ErrorMessages.AccountNotFound);

        var courseAccountSpecification = new GetCourseAccountSpecification(request.AccountId, request.CourseId);
        var courseAccount = courseAccountRepository.Get(courseAccountSpecification);
        
        if(courseAccount != null)
            throw new CourseAccountAlreadyExistsException(ErrorMessages.CourseAccountAlreadyExists);
        
        courseAccount = new CourseAccount(request.CourseId, request.AccountId, course.Price, CourseAccountStatusType.PendingPayment);
        courseAccountRepository.Add(courseAccount);
        await courseAccountRepository.SaveAsync(cancellationToken);

        return new Response<CreateCourseAccountForPaymentResponse>(new CreateCourseAccountForPaymentResponse
        {
            AccountId = courseAccount.AccountId,
            CourseId = courseAccount.CourseId,
            CourseName = course.Title,
            Price = course.Price.Amount,
            Currency = course.Price.Currency
        });
    }
}