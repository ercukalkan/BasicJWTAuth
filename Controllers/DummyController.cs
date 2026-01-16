using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Practice.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DummyController(ILogger<DummyController> _logger)
{
    [Authorize]
    [HttpGet("getdummy")]
    public ActionResult<IList<string>> GetDummyValues([FromQuery] int length)
    {
        _logger.LogTrace("LIST IS BEING CREATED");

        List<string> list = [];

        for (int i = 0; i < length; i++)
            list.Add($"value {i}");

        _logger.LogError("LIST HAS BEEN CREATED");

        return list;
    }
}