using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers;

[Authorize]
public class AttendanceController : Controller
{
    public IActionResult Index() => View();

    public IActionResult History() => View();
}
