namespace Content.API.Features.Courses.StudentComments;

public class GetAllStudentCommentsResponse
{
    public string Comment { get; set; }
    public string StudentFullName { get; set; }
    public string StudentTitle { get; set; }
    public string StudentImageUrl { get; set; }
    public int StarCount { get; set; }
}