using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Data.ValueObjects;
using Content.API.Enums;
using Content.API.Exceptions;
using Content.API.Specifications.AccountCourses;
using Content.API.Specifications.Courses;
using MassTransit;
using MediatR;
using SadeceMotor.Shared.Contracts.Course;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Content.API.Features.Courses.Update;

public class UpdateCourseRequestHandler(ICourseRepository courseRepository, ICourseAccountRepository courseAccountRepository, IBus bus, IStorage storage) : IRequestHandler<UpdateCourseRequest>
{
    public async Task Handle(UpdateCourseRequest request, CancellationToken cancellationToken)
    {
        var getCourseByIdSpecification = new GetCourseByIdSpecification(request.CourseId);
        var course = courseRepository.Get(getCourseByIdSpecification);
        bool sendOnlineCourseUrl = false;

        if (course == null)
        {
            throw new CourseNotFoundException(ErrorMessages.CourseNotFound);
        }

        if (!string.Equals(course.Slug, request.Slug, StringComparison.OrdinalIgnoreCase))
        {
            var existingUrl = courseRepository.Get(new GetCourseByUrlSpecification(request.Slug));
            if (existingUrl != null && existingUrl.CourseId != request.CourseId)
            {
                throw new CourseUrlAlreadyExistsException(ErrorMessages.CourseUrlAlready);
            }
        }

        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync($"academy/courses/{course.CourseId}", $"{course.Title.GenerateSlug()}-{DateTime.UtcNow.Ticks}", request.Image)
            : course.ImageUrl;

        if (course.CourseType == CourseType.Online && !string.IsNullOrWhiteSpace(request.Url) && course.Url != request.Url)
        {
            sendOnlineCourseUrl = true;
        }

        course.Update(request.Title, request.Description, request.CourseType, request.Url, request.IsCertificated, request.TrainerId, request.Location, request.TotalDuration, request.StartDate,
            request.WhatWillYouLearn, request.Price ?? new Money(0), request.DiscountedPrice, request.CourseStatus, request.Slug, request.Highlight, imageUrl, request.ModifiedBy);
        courseRepository.Update(course);
        await courseRepository.SaveAsync(cancellationToken);

        if (sendOnlineCourseUrl)
        {
            var getCourseAccountByCourseSpecification = new GetCourseAccountByCourseSpecification(course.CourseId);
            var courseAccounts = courseAccountRepository.GetAll(getCourseAccountByCourseSpecification);
            foreach (var courseAccount in courseAccounts)
            {
                await bus.Publish(new OnlineCourseUrlReady(course.CourseId, course.Title, course.Url, courseAccount.AccountId), cancellationToken);
            }
        }
    }
}