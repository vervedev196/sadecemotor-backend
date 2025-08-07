using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Lessons;
using MediatR;

namespace Content.API.Features.Courses.ChangeLessonStatus;

public class ChangeLessonStatusRequestHandler(ILessonRepository lessonRepository) : IRequestHandler<ChangeLessonStatusRequest>
{
    public async Task Handle(ChangeLessonStatusRequest request, CancellationToken cancellationToken)
    {
        var getLessonByIdSpecification = new GetLessonByIdSpecification(request.LessonId);
        var lesson = lessonRepository.Get(getLessonByIdSpecification);

        if (lesson == null)
        {
            throw new LessonNotFoundException(ErrorMessages.LessonNotFound);
        }
        
        lesson.ChangeStatus(request.Status, request.ModifiedBy);

        lessonRepository.Update(lesson);
        await lessonRepository.SaveAsync(cancellationToken);
    }
}