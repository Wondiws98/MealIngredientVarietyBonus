using System;
using System.Collections.Generic;
using System.Text;
using Vintagestory.API.Common;

namespace MealIngredientVarietyBonus.Helpers;

public static class MIVBKeys
{
    public const string MealVarietyCodeAttributeKey = "mealVarietyCode";
    
    public const string MealVarietyBonusesAttributeKey = "mealVarietyBonuses";

    public const string TotalVarietyBonusAttributeKey = "totalVarietyBonus";

    public static string GetFoodCategoryVarietyBonusAttributeKey(EnumFoodCategory enumFoodCategory) => enumFoodCategory.ToString().ToLower() + "VarietyBonus";

    public const string TotalVarietyBonusMulWorldConfigKey = "mIVB" + TotalVarietyBonusAttributeKey + "Mul";

    public static string GetFoodCategoryVarietyBonusMulWorldConfigKey(EnumFoodCategory enumFoodCategory) => "mIVB" + GetFoodCategoryVarietyBonusAttributeKey(enumFoodCategory) + "Mul";

    public const string ShowBonusInUIWorldConfigKey = "mIVBShowBonusInUI";
}
