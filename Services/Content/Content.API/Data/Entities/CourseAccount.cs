using Content.API.Data.ValueObjects;
using Content.API.Enums;
using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class CourseAccount : Entity
{
    public Guid CourseAccountId { get; protected set; }
    public Guid CourseId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public DateTime? StartDate { get; protected set; }
    public DateTime? EndDate { get; protected set; }
    public bool IsCompleted { get; protected set; }
    public bool IsCertificated { get; protected set; }
    public Money Price { get; protected set; }
    public Guid? LastLessonId { get; protected set; }
    public Time LastLessonTime { get; protected set; }
    public Guid? PaymentId { get; protected set; }
    public CourseAccountStatusType Status { get; protected set; }
    
    public Course Course { get; protected set; }
    
    private CourseAccount() { }
    
    public CourseAccount(Guid courseId, Guid accountId, Money price, CourseAccountStatusType statusType)
    {
        CourseAccountId = Guid.NewGuid();
        CourseId = courseId;
        AccountId = accountId;
        Price = price;
        LastLessonTime = new Time(0, 0, 0);
        CreatedUtc = DateTime.UtcNow;
        Status = statusType;
    }

    public void SetStartDate(DateTime startDate, string modifiedBy)
    {
        StartDate = startDate;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetEndDate(DateTime endDate, string modifiedBy)
    {
        EndDate = endDate;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetCompletedStatus(bool isCompleted, string modifiedBy)
    {
        IsCompleted = isCompleted;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetCertificateStatus(bool isCertificated, string modifiedBy)
    {
        IsCertificated = isCertificated;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetLastLesson(Guid lastLessonId, Time lastLessonTime, string modifiedBy)
    {
        LastLessonId = lastLessonId;
        LastLessonTime = lastLessonTime;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
    
    public void SetPayment(Guid paymentId, string modifiedBy)
    {
        PaymentId = paymentId;
        Status = CourseAccountStatusType.Active;
        ModifiedBy = modifiedBy;
        ModifiedUtc = DateTime.UtcNow;
    }
}