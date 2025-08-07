namespace Content.API.Features.Persons.GetAll;

public class GetAllPersonsResponse
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string Email { get; set; }
    public string ImageUrl { get; set; }
}