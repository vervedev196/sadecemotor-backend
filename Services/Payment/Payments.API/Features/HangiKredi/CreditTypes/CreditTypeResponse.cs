namespace Payments.API.Features.HangiKredi.CreditTypes;

public class CreditTypeResponse
{
    public string Status { get; set; }
    public List<CreditCategory> data { get; set; }
    public string Message { get; set; }
}

public class CreditCategory
{
    public int Id { get; set; }
    public string Name { get; set; }
}