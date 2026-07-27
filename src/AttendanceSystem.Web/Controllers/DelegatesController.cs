using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers;

[Authorize]
public class DelegatesController : Controller
{
    public IActionResult Index() => View();
}
