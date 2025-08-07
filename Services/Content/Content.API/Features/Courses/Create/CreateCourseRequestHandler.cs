using AutoMapper;
using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Data.ValueObjects;
using Content.API.Exceptions;
using Content.API.Specifications.Courses;
using Content.API.Specifications.Trainers;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;
using SadeceMotor.Shared.Models;

namespace Content.API.Features.Courses.Create;

public class CreateCourseRequestHandler(ICourseRepository courseRepository, ITrainerRepository trainerRepository, IStorage storage, IMapper mapper)
    : IRequestHandler<CreateCourseRequest, Response<CreateCourseResponse>>
{
    public async Task<Response<CreateCourseResponse>> Handle(CreateCourseRequest request, CancellationToken cancellationToken)
    {
        var getTrainerByIdSpecification = new GetTrainerByIdSpecification(request.TrainerId);
        var isTrainerExists = trainerRepository.Any(getTrainerByIdSpecification);
        if (!isTrainerExists)
        {
            throw new TrainerNotFoundException(ErrorMessages.TrainerNotFound);
        }

        var existingUrl = courseRepository.Get(new GetCourseByUrlSpecification(request.Slug));
        if (existingUrl != null)
        {
            throw new CourseUrlAlreadyExistsException(ErrorMessages.CourseUrlAlready);
        }

        var course = new Course(request.Title, request.Description, request.Location, request.Price ?? new Money(0), request.DiscountedPrice, request.TotalDuration, request.IsCertificated, request.CourseType,
            request.Url, request.TrainerId, request.StartDate, request.CourseStatus, request.Slug, request.Highlight, request.WhatWillYouLearn, request.CreatedBy);

        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync($"academy/courses/{course.CourseId}", course.Title.GenerateSlug(), request.Image)
            : null;

        course.SetImageUrl(imageUrl);

        courseRepository.Add(course);
        await courseRepository.SaveAsync(cancellationToken);

        var result = mapper.Map<CreateCourseResponse>(course);
        var response = new Response<CreateCourseResponse>(result);
        return response;
    }
}