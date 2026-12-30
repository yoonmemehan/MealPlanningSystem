using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Meals.Web.Controllers;

[Authorize(Roles = "ADMIN")]
public class AdminOrderController : Controller
{
    public IActionResult Index() => View();
}
