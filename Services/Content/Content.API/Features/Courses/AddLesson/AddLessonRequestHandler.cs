using Content.API.Constants;
using Content.API.Data.Entities;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Courses;
using Content.API.Specifications.Lessons;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Content.API.Features.Courses.AddLesson;

public class AddLessonRequestHandler(ILessonRepository lessonRepository, 
    IStorage storage, ICourseRepository courseRepository) : IRequestHandler<AddLessonRequest>
{
    public async Task Handle(AddLessonRequest request, CancellationToken cancellationToken)
    {
        var courseSpecification = new GetCourseByIdSpecification(request.CourseId);
        var course = courseRepository.Get(courseSpecification);

        if (course == null)
        {
            throw new CourseNotFoundException(ErrorMessages.CourseNotFound);
        }
        
        var existingLesson = lessonRepository.Get(new GetLessonByOrderSpecification(request.CourseId, request.Order));
        if (existingLesson != null)
        {
            throw new LessonAlreadyExistsException(ErrorMessages.LessonAlreadyExists);
        }

        var lesson = new Lesson(request.Title, request.Description, request.VideoCode, request.Duration, request.Order, request.CourseId, request.Status, request.CreatedBy);
        
        var imageUrl = request.Image != null 
            ? await storage.UploadFileAsync($"academy/lessons/{lesson.LessonId}", lesson.Title.GenerateSlug(), request.Image)
            : string.Empty;
        
        lesson.SetImageUrl(imageUrl);
        
        lessonRepository.Add(lesson);
        await lessonRepository.SaveAsync(cancellationToken);
    }
}