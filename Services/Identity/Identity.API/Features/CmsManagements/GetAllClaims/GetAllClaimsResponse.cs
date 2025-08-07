namespace Identity.API.Features.CmsManagements.GetAllClaims
{
    public class GetAllClaimsResponse
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsActive { get; set; }
    }
}
