using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TenantPortal.API.Data;
using TenantPortal.API.Dto.Tenant;

namespace TenantPortal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TenantController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public TenantController(ApplicationDbContext db) 
        {
            _db = db;
        }

        //[HttpPost]
        //public IActionResult CreateTenant(Tenant tenant)
        //{
        //    _db.Tenants.Add(tenant);
        //    _db.SaveChanges();
        //    return Ok(tenant);
        //}

        //[HttpGet]
        //public IActionResult GetTenants()
        //{
        //    var tenants = _db.Tenants.ToList();
        //            Select(n => new )
        //}
        //{
        //    var tenants = _db.Tenants.ToList();
        //    return Ok(tenants);
        //}

        [HttpGet("{id}")]
        public IActionResult GetTenantId(int id)
        {
            var tenant = _db.Tenants.FirstOrDefault(n => n.Id == id);
            if (tenant == null)
            {
                return NotFound();
            }
            var tenantDto = new TenantDto()
            {
                Id = tenant.Id,
                FullName = tenant.FullName,
                Gender = tenant.Gender,
            };

            return Ok(tenantDto);
        }
    }
}
