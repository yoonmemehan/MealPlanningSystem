using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCateenManagement.Model.Common;
using SmartCateenManagement.Web.Services;

namespace Meals.Web.Controllers;

[Authorize(Roles = "ADMIN")]
public class AdminReportsController(ApiClient api) : Controller
{
    public async Task<IActionResult> Index()
    {
        if (string.IsNullOrEmpty(HttpContext.Session.GetString("JwtToken")))
            return RedirectToAction("Login", "AdminAuth");

        var res = await api.GetAsync<ApiResponse<AdminReportsVm>>("api/admin/data/reports");
        return View(res?.Data ?? new AdminReportsVm());
    }

    public sealed class AdminReportsVm
    {
        public string ReportDate { get; set; } = DateTime.Now.ToString("MM/dd/yyyy");
        public List<ReportRowVm> DailyRows { get; set; } = [];
        public List<ReportRowVm> WeeklyRows { get; set; } = [];
    }

    public sealed class ReportRowVm
    {
        public string DishName { get; set; } = "";
        public string MealType { get; set; } = "";
        public int Prepared { get; set; }
        public int EmpPreOrders { get; set; }
        public int WalkInEmp { get; set; }
        public int EmpServed { get; set; }
        public int SkippedNoShow { get; set; }
        public int ExternalSold { get; set; }
        public decimal ExternalRevenue { get; set; }
    }
}
