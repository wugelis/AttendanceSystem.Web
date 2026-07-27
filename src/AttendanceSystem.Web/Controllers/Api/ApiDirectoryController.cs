using AttendanceSystem.Web.Data;
using AttendanceSystem.Web.Models.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AttendanceSystem.Web.Controllers.Api;

/// <summary>提供所有登入使用者可查詢的最小員工名冊（僅 Id/姓名），供代理人選擇等場景使用。</summary>
[Route("api/v1/directory")]
public class ApiDirectoryController(UserManager<ApplicationUser> userManager, ApplicationDbContext db)
    : ApiControllerBase(userManager)
{
    [HttpGet("users")]
    public async Task<IActionResult> GetUsers(CancellationToken ct)
    {
        var users = await db.Users
            .Where(u => u.IsActive)
            .OrderBy(u => u.FullName)
            .Select(u => new { id = u.Id, fullName = u.FullName })
            .ToListAsync(ct);
        return Ok(users);
    }
}
