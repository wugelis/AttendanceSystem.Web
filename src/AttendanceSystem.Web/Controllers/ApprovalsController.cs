using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers;

[Authorize]
public class ApprovalsController : Controller
{
    public IActionResult Index() => View();
}
