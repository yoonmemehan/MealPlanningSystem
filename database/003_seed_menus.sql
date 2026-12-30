-- Seed 4 sample foods and today's published Breakfast & Lunch menus
-- Safe to run multiple times (uses IF NOT EXISTS)

DECLARE @AdminId INT = (SELECT TOP 1 UserId FROM dbo.TblUsers WHERE Role = N'ADMIN' ORDER BY UserId);
IF @AdminId IS NULL SET @AdminId = 1;

IF NOT EXISTS (SELECT 1 FROM dbo.TblFoods WHERE Name = N'မုန့်ဟင်းခါး')
BEGIN
    INSERT INTO dbo.TblFoods (Name, Category, ImageUrl, Ingredients, MeatType, IsVegetarian, IsHalal, SpiceLevel, OilLevel, SugarLevel, SaltLevel, ExternalPrice, IsSubstituteDefault, IsActive, CreatedAt)
    VALUES (N'မုန့်ဟင်းခါး', N'BREAKFAST', NULL, N'Fish broth, rice noodles, lemongrass, banana stem', N'FISH', 0, 1, N'MEDIUM', N'LOW', N'LOW', N'MEDIUM', 6500, 0, 1, GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM dbo.TblFoods WHERE Name = N'ကြက်သားဟင်း')
BEGIN
    INSERT INTO dbo.TblFoods (Name, Category, ImageUrl, Ingredients, MeatType, IsVegetarian, IsHalal, SpiceLevel, OilLevel, SugarLevel, SaltLevel, ExternalPrice, IsSubstituteDefault, IsActive, CreatedAt)
    VALUES (N'ကြက်သားဟင်း', N'LUNCH', NULL, N'Chicken, onions, garlic, ginger, turmeric', N'CHICKEN', 0, 1, N'MEDIUM', N'MEDIUM', N'MEDIUM', N'MEDIUM', 6500, 0, 1, GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM dbo.TblFoods WHERE Name = N'ပုစွန်ချဉ်စပ်')
BEGIN
    INSERT INTO dbo.TblFoods (Name, Category, ImageUrl, Ingredients, MeatType, IsVegetarian, IsHalal, SpiceLevel, OilLevel, SugarLevel, SaltLevel, ExternalPrice, IsSubstituteDefault, IsActive, CreatedAt)
    VALUES (N'ပုစွန်ချဉ်စပ်', N'LUNCH', NULL, N'Shrimp/prawns, tamarind, chili, garlic', N'SEAFOOD', 0, 1, N'MEDIUM', N'MEDIUM', N'LOW', N'MEDIUM', 6500, 0, 1, GETDATE());
END

IF NOT EXISTS (SELECT 1 FROM dbo.TblFoods WHERE Name = N'ပဲဟင်း / Substitute')
BEGIN
    INSERT INTO dbo.TblFoods (Name, Category, ImageUrl, Ingredients, MeatType, IsVegetarian, IsHalal, SpiceLevel, OilLevel, SugarLevel, SaltLevel, ExternalPrice, IsSubstituteDefault, IsActive, CreatedAt)
    VALUES (N'ပဲဟင်း / Substitute', N'BOTH', NULL, N'Yellow lentils, garlic, curry leaves', N'PLANT_BASED', 1, 1, N'LOW', N'LOW', N'LOW', N'MEDIUM', 6500, 1, 1, GETDATE());
END

DECLARE @BreakfastFoodId INT = (SELECT TOP 1 FoodId FROM dbo.TblFoods WHERE Name = N'မုန့်ဟင်းခါး');
DECLARE @LunchFoodId INT = (SELECT TOP 1 FoodId FROM dbo.TblFoods WHERE Name = N'ကြက်သားဟင်း');
DECLARE @SubFoodId INT = (SELECT TOP 1 FoodId FROM dbo.TblFoods WHERE Name = N'ပဲဟင်း / Substitute');
DECLARE @Today DATE = CAST(GETDATE() AS DATE);

-- Today's Breakfast Menu
IF NOT EXISTS (SELECT 1 FROM dbo.TblDailyMenus WHERE MenuDate = @Today AND MealType = N'BREAKFAST')
BEGIN
    INSERT INTO dbo.TblDailyMenus (MenuDate, MealType, CutoffTime, IsPublished, CreatedBy, CreatedAt)
    VALUES (@Today, N'BREAKFAST', DATEADD(HOUR, 9, CAST(@Today AS DATETIME2)), 1, @AdminId, GETDATE());

    DECLARE @BMenuId INT = SCOPE_IDENTITY();
    INSERT INTO dbo.TblDailyMenuItems (MenuId, FoodId, DishRole)
    VALUES (@BMenuId, @BreakfastFoodId, N'MAIN'),
           (@BMenuId, @SubFoodId, N'SUBSTITUTE');
END

-- Today's Lunch Menu
IF NOT EXISTS (SELECT 1 FROM dbo.TblDailyMenus WHERE MenuDate = @Today AND MealType = N'LUNCH')
BEGIN
    INSERT INTO dbo.TblDailyMenus (MenuDate, MealType, CutoffTime, IsPublished, CreatedBy, CreatedAt)
    VALUES (@Today, N'LUNCH', DATEADD(HOUR, 11, CAST(@Today AS DATETIME2)), 1, @AdminId, GETDATE());

    DECLARE @LMenuId INT = SCOPE_IDENTITY();
    INSERT INTO dbo.TblDailyMenuItems (MenuId, FoodId, DishRole)
    VALUES (@LMenuId, @LunchFoodId, N'MAIN'),
           (@LMenuId, @SubFoodId, N'SUBSTITUTE');
END
GO
