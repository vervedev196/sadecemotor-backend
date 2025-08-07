using Content.API.Constants;
using Content.API.Data.Interfaces;
using Content.API.Exceptions;
using Content.API.Specifications.Courses;
using MediatR;

namespace Content.API.Features.Courses.RemoveImage;

public class RemoveCourseImageRequestHandler(ICourseRepository courseRepository) : IRequestHandler<RemoveCourseImageRequest>
{
    public async Task Handle(RemoveCourseImageRequest request, CancellationToken cancellationToken)
    {
        var getCourseByIdSpecification = new GetCourseByIdSpecification(request.CourseId);
        var course = courseRepository.Get(getCourseByIdSpecification);
        if (course == null)
        {
            throw new CourseNotFoundException(ErrorMessages.CourseNotFound);
        }

        course.RemoveCourseImage(request.ModifiedBy);
        courseRepository.Update(course);
        await courseRepository.SaveAsync(cancellationToken);
    }
}