using Content.API.Data.Interfaces;
using Content.API.Specifications.AccountCourses;
using MediatR;

namespace Content.API.Features.Courses.SetLastVideoPosition;

public class SetLastVideoPositionRequestHandler(ICourseAccountRepository courseAccountRepository) : IRequestHandler<SetLastVideoPositionRequest>
{
    public async Task Handle(SetLastVideoPositionRequest request, CancellationToken cancellationToken)
    {
        var courseAccountSpecification = new GetCourseAccountSpecification(request.CourseAccountId);
        var courseAccount = courseAccountRepository.Get(courseAccountSpecification);
        courseAccount.SetLastLesson(request.LessonId, request.Time, request.ModifiedBy);
        courseAccountRepository.Update(courseAccount);
        await courseAccountRepository.SaveAsync(cancellationToken);
    }
}