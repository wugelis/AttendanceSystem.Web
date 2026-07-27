using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AttendanceSystem.Web.Areas.Identity.Pages.Account;

/// <summary>自助註冊已停用；帳號僅能由管理者於「員工管理」建立。</summary>
public class RegisterModel : PageModel
{
    public void OnGet()
    {
    }
}
