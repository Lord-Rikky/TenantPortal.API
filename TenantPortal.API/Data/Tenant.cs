namespace TenantPortal.API.Data
{
    public class Tenant
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Gender { get; set; }
        public bool MaritalStatus { get; set; }

        public decimal Rent {  get; set; }
        public int FamilySIze { get; set; }

        public int LandlordId { get; set; }
        public Landlord Landlord { get; set; }
    }
}
