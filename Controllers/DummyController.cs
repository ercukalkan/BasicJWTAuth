using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWT_Practice.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DummyController(ILogger<DummyController> _logger) : ControllerBase
{
    [Authorize]
    [HttpGet("getdummy")]
    public ActionResult<IList<string>> GetDummyValues()
    {
        var currentUser = HttpContext.User;
        int spentTimeWithCompany = 0;
        List<string> list = [];

        if (currentUser.HasClaim(c => c.Type == "JoinDate"))
        {
            DateTime date = DateTime.Parse(currentUser.Claims.FirstOrDefault(c => c.Type == "JoinDate")!.Value);
            spentTimeWithCompany = DateTime.Today.Year - date.Year;
        }

        if (spentTimeWithCompany > 5)
        {
            _logger.LogWarning("LIST IS BEING CREATED");

            for (int i = 0; i < spentTimeWithCompany; i++)
                list.Add($"more than 5 years: {i * 5}");
        }
        else
        {
            for (int i = 0; i < 3; i++)
                list.Add($"value {i}");
        }

        _logger.LogWarning("LIST HAS BEEN CREATED");

        return list;
    }
}