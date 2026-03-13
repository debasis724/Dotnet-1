using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiJwtRoleBasedAccess.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        [Authorize(Roles = "customer")]
        [HttpGet("customer-data")]
        public IActionResult GetCustomerData()
        {
            return Ok("This is customer data only for customer");
        }
    }
}
