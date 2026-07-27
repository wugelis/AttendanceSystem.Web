using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers.Api;

[Route("api/v1/attendance")]
public class ApiAttendanceController(UserManager<ApplicationUser> userManager, IAttendanceService attendanceService)
    : ApiControllerBase(userManager)
{
    [HttpPost("clock-in")]
    public async Task<IActionResult> ClockIn(CancellationToken ct)
    {
        var result = await attendanceService.ClockInAsync(CurrentUserId, ct);
        return result.Succeeded ? Ok(result.Record) : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpPost("clock-out")]
    public async Task<IActionResult> ClockOut(CancellationToken ct)
    {
        var result = await attendanceService.ClockOutAsync(CurrentUserId, ct);
        return result.Succeeded ? Ok(result.Record) : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpGet("my")]
    public async Task<IActionResult> GetMy([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken ct)
        => Ok(await attendanceService.GetHistoryAsync(CurrentUserId, from, to, ct));

    [HttpGet]
    [Authorize(Roles = AppRoles.Admin)]
    public async Task<IActionResult> GetAll([FromQuery] DateOnly? from, [FromQuery] DateOnly? to, [FromQuery] string? userId, CancellationToken ct)
        => Ok(await attendanceService.GetAllAsync(from, to, userId, ct));
}
