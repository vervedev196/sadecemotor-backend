using SadeceMotor.Shared.EntityFramework.Abstractions;

namespace Content.API.Data.Entities;

public class Certificate : Entity
{
    public Guid CertificateId { get; protected set; }
    public Guid CourseId { get; protected set; }
    public Guid AccountId { get; protected set; }
    public DateTime? CertificateDate { get; protected set; }
    public string? CertificateUrl { get; protected set; }
    
    public virtual Course Course { get; protected set; }
    
    private Certificate() { }
    
    public Certificate(Guid courseId, Guid accountId, DateTime certificateDate, string certificateUrl)
    {
        CertificateId = Guid.NewGuid();
        CourseId = courseId;
        AccountId = accountId;
        CertificateDate = certificateDate;
        CertificateUrl = certificateUrl;
        CreatedUtc = DateTime.UtcNow;
    }
    
}