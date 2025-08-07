namespace Payments.API.Services.HangiKredi;

public class CreditServiceProductListRespone
{
    public string Status { get; set; }
    public List<CreditServiceProductDetail> Product { get; set; }
    public string Message { get; set; }
}



