namespace Identity.API.Features.CmsManagements.GetRoles
{
    public class GetRolesResponse
    {
        public Guid Id { get; set; }
        public string? Name { get; set; }
        public bool UserInRole { get; set; }
    }
}
