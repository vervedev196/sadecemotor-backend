namespace Notifications.API.Features.AccountNotificationPermission.GetByModule;

public class GetNotificationPermissionsResponse
{
    public string? CategoryName { get; set; }
    public List<GetNotificationPermissionsResponsePermission>? Permissions { get; set; }
}

public class GetNotificationPermissionsResponsePermission
{
    public Guid Id { get; set; }
    public string? Name { get; set; }
    public bool Email { get; set; }
    public bool Mobile { get; set; }
}