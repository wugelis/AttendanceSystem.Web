using AttendanceSystem.Web.Models.Domain;
using AttendanceSystem.Web.Models.Dto;
using AttendanceSystem.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AttendanceSystem.Web.Controllers.Api;

[Route("api/v1/delegates")]
public class ApiDelegatesController(UserManager<ApplicationUser> userManager, IDelegateService delegateService)
    : ApiControllerBase(userManager)
{
    [HttpGet]
    public async Task<IActionResult> GetMine(CancellationToken ct)
        => Ok(await delegateService.GetForUserAsync(CurrentUserId, ct));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDelegateRequest request, CancellationToken ct)
    {
        var result = await delegateService.CreateAsync(CurrentUserId, request, ct);
        return result.Succeeded ? NoContent() : BadRequest(new { message = result.ErrorMessage });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var result = await delegateService.DeleteAsync(CurrentUserId, id, ct);
        return result.Succeeded ? NoContent() : BadRequest(new { message = result.ErrorMessage });
    }
}
