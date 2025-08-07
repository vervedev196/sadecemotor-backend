namespace SadeceMotor.Shared.Contracts.Course;

public record OnlineCourseUrlReady(Guid CourseId, string CourseName, string Url, Guid AccountId);