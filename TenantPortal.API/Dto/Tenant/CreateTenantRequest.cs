namespace TenantPortal.API.Dto.Tenant
{
    public class CreateTenantRequest
    {
        public string FullName { get; set; }
        public string Gender { get; set; }
        public bool MaritalStatus { get; set; }

        public decimal Rent { get; set; }
        public int FamilySIze { get; set; }
    }
}
