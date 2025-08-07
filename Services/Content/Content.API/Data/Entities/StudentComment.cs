using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class StudentComment : Entity
{
    public Guid StudentCommentId { get; protected set; }
    public string Comment { get; protected set; }
    public string StudentFullName { get; protected set; }
    public string StudentTitle { get; protected set; }
    public string StudentImageUrl { get; protected set; }
    public int StarCount { get; protected set; }
  
    private StudentComment() { }
    
    public StudentComment(string comment, string studentFullName, string studentTitle, string studentImageUrl, int starCount, string createdBy)
    {
        StudentCommentId = Guid.NewGuid();
        Comment = comment;
        StudentFullName = studentFullName;
        StudentTitle = studentTitle;
        StudentImageUrl = studentImageUrl;
        StarCount = starCount;
        CreatedBy = createdBy;
        CreatedUtc = DateTime.UtcNow;
    }
}