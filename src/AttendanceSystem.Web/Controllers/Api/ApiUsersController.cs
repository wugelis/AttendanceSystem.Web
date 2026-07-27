using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Models.Dto;
using AttendanceSystem.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers.Api;

[Authorize(Roles = AppRoles.Admin)]
[Route("api/v1/users")]
public class ApiUsersController(UserManager<ApplicationUser> userManager, IUserManagementService userService)
    : ApiControllerBase(userManager)
{
    [HttpGet]
    public async Task<ActionResult<List<UserSummaryDto>>> GetAll(CancellationToken ct)
        => Ok(await userService.GetAllAsync(ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request, CancellationToken ct)
    {
        var (result, userId) = await userService.CreateUserAsync(request, ct);
        if (!result.Succeeded)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }
        return CreatedAtAction(nameof(GetAll), new { id = userId }, new { id = userId });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateUserRequest request, CancellationToken ct)
    {
        var result = await userService.UpdateUserAsync(id, request, ct);
        if (!result.Succeeded)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, [FromQuery] bool force, CancellationToken ct)
    {
        if (!force && await userService.HasOpenRequestsAsync(id, ct))
        {
            return Conflict(new { message = "該使用者尚有未結案的假單或加班單，請確認是否仍要刪除（加上 force=true 以強制刪除）" });
        }

        var result = await userService.DeleteUserAsync(id, ct);
        if (!result.Succeeded)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }
        return NoContent();
    }

    [HttpPost("{id}/resend-password-email")]
    public async Task<IActionResult> ResendPasswordEmail(string id, CancellationToken ct)
    {
        var result = await userService.ResendPasswordEmailAsync(id, ct);
        if (!result.Succeeded)
        {
            return BadRequest(new { message = result.ErrorMessage });
        }
        return NoContent();
    }
}
