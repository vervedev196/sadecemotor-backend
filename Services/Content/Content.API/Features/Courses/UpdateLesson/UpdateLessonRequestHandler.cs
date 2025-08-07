using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Lessons;
using MediatR;
using SadeceMotor.Shared.Extensions;
using SadeceMotor.Shared.Interfaces;

namespace Content.API.Features.Courses.UpdateLesson;

public class UpdateLessonRequestHandler(ILessonRepository lessonRepository, IStorage storage)
    : IRequestHandler<UpdateLessonRequest>
{
    public async Task Handle(UpdateLessonRequest request, CancellationToken cancellationToken)
    {
        var getLessonByIdSpecification = new GetLessonByIdSpecification(request.LessonId);
        var lesson = lessonRepository.Get(getLessonByIdSpecification);

        if (lesson == null)
        {
            throw new LessonNotFoundException(ErrorMessages.LessonNotFound);
        }

        var existingLesson = lessonRepository.Get(new GetLessonByOrderSpecification(
            lesson.CourseId,
            request.Order
        ));

        if (existingLesson != null && existingLesson.LessonId != request.LessonId)
        {
            throw new LessonAlreadyExistsException(ErrorMessages.LessonAlreadyExists);
        }
        
        lesson.Update(request.Title, request.Description, request.VideoCode, request.Duration, request.Order,
            request.Status, request.ModifiedBy);

        var imageUrl = request.Image != null
            ? await storage.UploadFileAsync(
                $"academy/lessons/{lesson.LessonId}", 
                $"{lesson.Title.GenerateSlug()}-{DateTime.UtcNow.Ticks}", 
                request.Image)
            : lesson.ImageUrl;

        lesson.SetImageUrl(imageUrl);

        lessonRepository.Update(lesson);
        await lessonRepository.SaveAsync(cancellationToken);
    }
}