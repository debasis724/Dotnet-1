using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApiJwtRoleBasedAccess.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserInfoController : ControllerBase
    {
        [Authorize(Roles = "user")]
        [HttpGet("user-data")]
        public IActionResult GetUserData()
        {
            return Ok("This is user data only for user");
        }
    }
}
