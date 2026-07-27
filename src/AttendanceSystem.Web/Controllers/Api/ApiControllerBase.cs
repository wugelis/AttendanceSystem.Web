using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using AttendanceSystem.Web.Models.Domain;

namespace AttendanceSystem.Web.Controllers.Api;

[ApiController]
[Authorize]
public abstract class ApiControllerBase(UserManager<ApplicationUser> userManager) : ControllerBase
{
    protected string CurrentUserId => userManager.GetUserId(User)
        ?? throw new InvalidOperationException("使用者未登入");
}
