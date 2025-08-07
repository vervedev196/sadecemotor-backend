namespace Content.API.Features.Certificates.AccountCertificates;

public class GetAccountCertificatesResponse
{
    public Guid CertificateId { get; set; }
    public Guid CourseId { get; set; }
    public string CourseName { get; set; }
    public DateTime? CertificateDate { get; set; }
    public string? CertificateUrl { get; set; }
}