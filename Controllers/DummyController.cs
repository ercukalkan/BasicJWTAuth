using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Practice.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DummyController : ControllerBase
{
    [Authorize]
    [HttpGet("getdummy")]
    public ActionResult<IList<string>> GetDummyValues()
    {
        return Ok(new List<string> { "value 1", "value 2", "value 3", "value 4", "value 5" });
    }
}