namespace Identity.API.Features.Notifications.Permissions;

public class GetAllNotificationPermissionsResponse
{
    public Guid Id { get; set; }
    public string CategoryName { get; set; }
    public string Name { get; set; }
    public bool Email { get; set; }
    public bool Mobile { get; set; }
}