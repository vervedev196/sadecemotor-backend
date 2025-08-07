namespace Content.API.Features.Trainers.GetById;

public class GetTrainerByIdResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public string? ImageUrl { get; set; }
}