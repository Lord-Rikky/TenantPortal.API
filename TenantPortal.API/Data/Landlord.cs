namespace TenantPortal.API.Data
{
    public class Landlord
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }

        
        public List<Tenant> Tenants { get; set; }
    }
}
