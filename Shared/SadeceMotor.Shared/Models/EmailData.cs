namespace SadeceMotor.Shared.Models;

public class EmailData
{
    public string Subject { get; set; }
    public string ToFullName { get; set; }
    public string ToEmail { get; set; }
    public string HtmlBody { get; set; }
    public Dictionary<string, string> DynamicFields { get; set; }
}