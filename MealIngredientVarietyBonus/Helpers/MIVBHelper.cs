using MealIngredientVarietyBonus.Config;
using System;
using System.Collections.Generic;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Datastructures;
using Vintagestory.API.Util;
using Vintagestory.GameContent;

using static MealIngredientVarietyBonus.Helpers.MIVBKeys;

namespace MealIngredientVarietyBonus.Helpers;

public static class MIVBHelper
{
    public static readonly IEnumerable<EnumFoodCategory> ValidFoodCategories = GetAllValidFoodCategories();

    public static Dictionary<string, int> DictionaryFromStacks(ItemStack?[] ingredientStacks)
    {
        Dictionary<string, int> mealVarietyBonuses = [];

        int totalVariety = -1;
        string[] foundMealVarietyCode = [];

        foreach (var ingredientStack in ingredientStacks)
        {
            if (ingredientStack == null
                || !TryGetStackFoodCategory(ingredientStack, out EnumFoodCategory foodCategory)
                || !IsFoodCategoryValid(foodCategory))
                continue;

            string mealVarietyCode = ingredientStack.Collectible.Attributes[MealVarietyCodeAttributeKey].AsString(ingredientStack.Collectible.Code.Path);

            if (!foundMealVarietyCode.Contains(mealVarietyCode))
            {
                foundMealVarietyCode = [.. foundMealVarietyCode, mealVarietyCode];
                totalVariety += 1;

                IncrementOrAddFoodCategory(foodCategory, ref mealVarietyBonuses);
            }
        }

        mealVarietyBonuses.RemoveAll((_, v) => v <= 0);

        if (totalVariety > 0)
            mealVarietyBonuses[TotalVarietyBonusAttributeKey] = totalVariety;

        return mealVarietyBonuses;
    }

    private static void IncrementOrAddFoodCategory(EnumFoodCategory enumFoodCategory, ref Dictionary<string, int> mealVarietyBonuses)
    {
        var foodCategoryKey = GetFoodCategoryVarietyBonusAttributeKey(enumFoodCategory);

        if (!mealVarietyBonuses.TryGetValue(foodCategoryKey, out int bonus))
        {
            bonus = -1;
            mealVarietyBonuses[foodCategoryKey] = bonus;
        }

        mealVarietyBonuses[foodCategoryKey] = bonus + 1;
    }

    public static Dictionary<string, int> DictionaryFromTreeAttribute(TreeAttribute mealVarietyBonusesTreeAttribute)
    {
        Dictionary<string, int> mealVarietyBonuses = [];

        mealVarietyBonusesTreeAttribute.Foreach((kvp) =>
        {
            if (kvp.Value is IntAttribute intAttribute)
                mealVarietyBonuses[kvp.Key] = intAttribute.value;
        });

        return mealVarietyBonuses;
    }

    public static TreeAttribute TreeAttributeFromDictionary(Dictionary<string, int> mealVarietyBonusesDictionary)
    {
        TreeAttribute mealVarietyBonuses = new();

        mealVarietyBonusesDictionary.Foreach((kvp) => mealVarietyBonuses.SetInt(kvp.Key, kvp.Value));

        return mealVarietyBonuses;
    }

    public static TreeAttribute TreeAttributeFromStack(ItemStack?[] ingredientStacks)
    {
        return TreeAttributeFromDictionary(DictionaryFromStacks(ingredientStacks));
    }

    public static bool IsFoodCategoryValid(EnumFoodCategory enumFoodCategory) => ValidFoodCategories.Contains(enumFoodCategory);

    private static IEnumerable<EnumFoodCategory> GetAllValidFoodCategories()
    {
        var values = Enum.GetValues<EnumFoodCategory>();

        for (int i = 0; i < 5; i++)
            yield return values[i];
    }

    public static bool TryGetMealVarietyBonusesAttributes(ITreeAttribute attributes, out TreeAttribute? mealVarietyBonuses)
    {
        mealVarietyBonuses = null;

        if (attributes.HasAttribute(MealVarietyBonusesAttributeKey) && attributes[MealVarietyBonusesAttributeKey] is TreeAttribute treeAtt)
            mealVarietyBonuses = treeAtt;

        return mealVarietyBonuses != null;
    }

    private static bool TryGetFoodCategoryBonus(TreeAttribute mealVarietyBonuses, EnumFoodCategory enumFoodCategory, out int bonus)
    {
        return TryGetBonus(mealVarietyBonuses, GetFoodCategoryVarietyBonusAttributeKey(enumFoodCategory), out bonus);
    }

    private static bool TryGetTotalBonus(TreeAttribute mealVarietyBonuses, out int bonus)
    {
        return TryGetBonus(mealVarietyBonuses, TotalVarietyBonusAttributeKey, out bonus);
    }

    private static bool TryGetBonus(TreeAttribute mealVarietyBonuses, string key, out int bonus)
    {
        bonus = mealVarietyBonuses.GetAsInt(key, 0);

        return bonus > 0;
    }

    public static int GetFoodCategoryBonus(TreeAttribute mealVarietyBonuses, EnumFoodCategory enumFoodCategory)
    {
        if (IsFoodCategoryValid(enumFoodCategory) && TryGetFoodCategoryBonus(mealVarietyBonuses, enumFoodCategory, out int bonus))
            return bonus;

        return 0;
    }

    public static int GetTotalBonus(TreeAttribute mealVarietyBonuses)
    {
        if (TryGetTotalBonus(mealVarietyBonuses, out int totalBonus))
            return totalBonus;

        return 0;
    }

    private static bool TryGetStackFoodCategory(ItemStack itemStack, out EnumFoodCategory foodCategory)
    {
        foodCategory = EnumFoodCategory.Unknown;

        if (itemStack.Collectible is CollectibleObject collectible && TryGetCollectibleFoodNutritionProperties(collectible, out FoodNutritionProperties? nutritionProperties) && nutritionProperties != null)
            foodCategory = nutritionProperties.FoodCategory;

        return foodCategory != EnumFoodCategory.Unknown;
    }

    private static bool TryGetCollectibleFoodNutritionProperties(CollectibleObject collectible, out FoodNutritionProperties? nutritionProperties)
    {
        nutritionProperties = collectible.MatterState switch
        {
            EnumMatterState.Liquid => GetLiquidNutritionProperties(collectible),
            _ => GetSolidNutritionProperties(collectible),
        };

        return nutritionProperties != null;
    }

    private static FoodNutritionProperties? GetSolidNutritionProperties(CollectibleObject collectible)
    {
        return collectible.Attributes["nutritionPropsWhenInMeal"]?.AsObject<FoodNutritionProperties>(null) ?? collectible.GetNutritionProperties(null, null, null);
    }

    private static FoodNutritionProperties? GetLiquidNutritionProperties(CollectibleObject collectible)
    {
        FoodNutritionProperties? foodProp = null;
        var containerProp = collectible.Attributes["waterTightContainerProps"]?.AsObject<WaterTightContainableProps>(null);

        if (containerProp != null)
            foodProp = containerProp.NutritionPropsPerLitreWhenInMeal ?? containerProp.NutritionPropsPerLitre;

        return foodProp;
    }

    public static float GetSatietyMultiplier(EnumFoodCategory foodCategory, int bonus, int totalBonus) => (totalBonus * MIVBConfig.GetTotalBonus()) + (bonus * MIVBConfig.GetFoodCategoryBonus(foodCategory));
}
