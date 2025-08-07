namespace Content.API.Features.Certificates.GetAll;

public class GetAllCertificatesResponse
{
    public Guid CertificateId { get; set; }
    public Guid AccountId { get; set; }
    public Guid CourseId { get; set; }
    public string CourseName { get; set; }
    public DateTime? CertificateDate { get; set; }
    public string? CertificateUrl { get; set; }
}