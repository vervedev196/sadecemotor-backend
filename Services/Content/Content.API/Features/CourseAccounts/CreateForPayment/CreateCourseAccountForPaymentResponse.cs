namespace Content.API.Features.CourseAccounts.CreateForPayment;

public class CreateCourseAccountForPaymentResponse
{
    public Guid AccountId { get; set; }
    public Guid CourseId { get; set; }
    public string CourseName { get; set; }
    public decimal Price { get; set; }
    public string Currency { get; set; }
}