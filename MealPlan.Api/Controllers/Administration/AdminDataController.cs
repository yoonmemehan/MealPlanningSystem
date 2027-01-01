using MealPlan.Domain;
using MealPlan.Domain.AppDbContextModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MealPlan.Api.Controllers.Administration;

[ApiController]
[Route("api/admin/data")]
[Authorize(Roles = "ADMIN")]
public sealed class AdminDataController(AppDbContext db) : ControllerBase
{
    [HttpGet("reports")]
    public async Task<IActionResult> GetReports()
    {
        var todayDate = DateOnly.FromDateTime(BusinessClock.Today);
        var weekStartDate = todayDate.AddDays(-6);

        var todayOrders = await db.TblOrders.AsNoTracking()
            .Include(o => o.Menu)
            .Include(o => o.User)
            .Where(o => o.Menu != null && o.Menu.MenuDate == todayDate && o.OrderStatus != "CANCELLED")
            .ToListAsync();

        var weekOrders = await db.TblOrders.AsNoTracking()
            .Include(o => o.Menu)
            .Include(o => o.User)
            .Where(o => o.Menu != null && o.Menu.MenuDate >= weekStartDate && o.Menu.MenuDate <= todayDate && o.OrderStatus != "CANCELLED")
            .ToListAsync();

        var foods = await db.TblFoods.AsNoTracking().ToDictionaryAsync(f => f.FoodId, f => f.Name);

        static List<ReportRowDto> BuildRows(List<TblOrder> orders, Dictionary<int, string> foodMap) =>
            orders
                .GroupBy(o => new { MealType = o.Menu?.MealType ?? "LUNCH", FoodId = o.FoodId ?? 0 })
                .Select(g => new ReportRowDto
                {
                    DishName = foodMap.GetValueOrDefault(g.Key.FoodId, $"Food #{g.Key.FoodId}"),
                    MealType = g.Key.MealType,
                    Prepared = g.Sum(x => x.Quantity),
                    EmpPreOrders = g.Where(x => x.User?.Role != "EXTERNAL").Sum(x => x.Quantity),
                    WalkInEmp = 0,
                    EmpServed = g.Where(x => x.User?.Role != "EXTERNAL" && (x.OrderStatus == "SERVED" || x.OrderStatus == "COMPLETED")).Sum(x => x.Quantity),
                    SkippedNoShow = g.Where(x => x.OrderStatus == "NO_SHOW" || x.OrderStatus == "EXPIRED").Sum(x => x.Quantity),
                    ExternalSold = g.Where(x => x.User?.Role == "EXTERNAL").Sum(x => x.Quantity),
                    ExternalRevenue = g.Where(x => x.User?.Role == "EXTERNAL").Sum(x => x.TotalPrice)
                })
                .ToList();

        return Ok(new
        {
            success = true,
            data = new AdminReportsDto
            {
                ReportDate = todayDate.ToString("MM/dd/yyyy"),
                DailyRows = BuildRows(todayOrders, foods),
                WeeklyRows = BuildRows(weekOrders, foods)
            }
        });
    }

    public sealed class AdminReportsDto
    {
        public string ReportDate { get; set; } = "";
        public List<ReportRowDto> DailyRows { get; set; } = [];
        public List<ReportRowDto> WeeklyRows { get; set; } = [];
    }

    public sealed class ReportRowDto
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
