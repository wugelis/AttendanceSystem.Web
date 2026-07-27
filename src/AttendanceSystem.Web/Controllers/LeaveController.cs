using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers;

[Authorize]
public class LeaveController : Controller
{
    public IActionResult Apply() => View();

    public IActionResult History() => View();
}
