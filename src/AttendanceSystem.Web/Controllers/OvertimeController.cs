using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers;

[Authorize]
public class OvertimeController : Controller
{
    public IActionResult Apply() => View();

    public IActionResult History() => View();
}
