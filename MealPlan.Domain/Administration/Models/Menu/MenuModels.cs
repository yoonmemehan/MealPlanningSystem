using System.ComponentModel.DataAnnotations;
using SmartCateenManagement.Model.Food;

namespace SmartCateenManagement.Model.Menu;

public static class DishRoles
{
    public const string Main = "MAIN";
    public const string Substitute = "SUBSTITUTE";
}

public class MenuItemDto
{
    public int MenuItemId { get; set; }
    public int FoodId { get; set; }
    public string DishRole { get; set; } = string.Empty;
    public FoodDto Food { get; set; } = null!;
}

public class DailyMenuDto
{
    public int MenuId { get; set; }
    public DateOnly MenuDate { get; set; }
    public string MealType { get; set; } = string.Empty;
    public DateTime CutoffTime { get; set; }
    public bool IsPublished { get; set; }
    public int CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<MenuItemDto> MainDishes { get; set; } = new();
    public List<MenuItemDto> SubstituteDishes { get; set; } = new();
}

public class SaveDailyMenuRequest
{
    [Required]
    public DateOnly MenuDate { get; set; }

    [Required, MaxLength(50)]
    public string MealType { get; set; } = string.Empty; // Breakfast / Lunch

    [Required]
    public DateTime CutoffTime { get; set; }

    public bool IsPublished { get; set; }

    [Required, MinLength(1), MaxLength(2)]
    public List<int> MainFoodIds { get; set; } = new();

    [MaxLength(2)]
    public List<int> SubstituteFoodIds { get; set; } = new();
}

public class PublishMenuRequest
{
    public bool IsPublished { get; set; }
}
