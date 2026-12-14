using HarmonyLib;
using MealIngredientVarietyBonus.Config;
using System;
using System.Linq;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Datastructures;
using Vintagestory.GameContent;

using static MealIngredientVarietyBonus.Helpers.MIVBHelper;
using static MealIngredientVarietyBonus.Helpers.MIVBKeys;

namespace MealIngredientVarietyBonus
{
    [HarmonyPatchCategory("server")]
    [HarmonyPatch(typeof(BlockContainer), nameof(BlockContainer.SetContents),
        argumentTypes: [typeof(ItemStack), typeof(ItemStack[])])]
    public class BlockContainerSetContentsPatch
    {
        public static void Postfix(ItemStack containerStack, ItemStack?[] stacks)
        {
            if (containerStack == null
                || !MIVBClassesConfig.GetMealClasses().Contains(containerStack.Collectible.Class)
                || containerStack.Attributes.HasAttribute(MealVarietyBonusesAttributeKey))
                return;
    
            var mealVarietyBonuses = TreeAttributeFromStack(stacks);

            // Add the variety bonus attributes even when their are no bonuses to prevent further attempts
            containerStack.Attributes[MealVarietyBonusesAttributeKey] = mealVarietyBonuses;
        }
    }

    [HarmonyPatchCategory("universal")]
    [HarmonyPatch(typeof(BlockMeal), nameof(BlockMeal.GetContentNutritionProperties),
        argumentTypes: [typeof(IWorldAccessor), typeof(ItemSlot), typeof(ItemStack?[]), typeof(EntityAgent), typeof(bool), typeof(float), typeof(float)])]
    public class BlockMealGetContentNutritionPropertiesPatch
    {
        public static void Postfix(ItemSlot inSlot, ref FoodNutritionProperties[] __result)
        {
            if (inSlot.Itemstack is not ItemStack itemStack
                || !TryGetMealVarietyBonusesAttributes(itemStack.Attributes, out TreeAttribute? mealVarietyBonuses)
                || mealVarietyBonuses == null
                || mealVarietyBonuses.Count <= 0)
                return;

            var totalBonus = GetTotalBonus(mealVarietyBonuses);

            foreach(var foodProp in __result)
            {
                var bonus = GetFoodCategoryBonus(mealVarietyBonuses, foodProp.FoodCategory);

                foodProp.Satiety *= 1 + GetSatietyMultiplier(foodProp.FoodCategory, bonus, totalBonus);
            }
        }
    }

    [HarmonyPatchCategory("client")]
    [HarmonyPatch(typeof(BlockMeal), nameof(BlockMeal.GetContentNutritionFacts),
        argumentTypes: [typeof(IWorldAccessor), typeof(ItemSlot), typeof(ItemStack?[]), typeof(EntityAgent), typeof(bool), typeof(float), typeof(float)])]
    public class BlockMealGetContentNutritionFactsPatch
    {
        public static void Postfix(ItemSlot inSlotorFirstSlot, ref string __result)
        {
            if (inSlotorFirstSlot.Itemstack is not ItemStack mealStack
                || !TryGetMealVarietyBonusesAttributes(mealStack.Attributes, out TreeAttribute? mealVarietyBonuses)
                || mealVarietyBonuses == null
                || mealVarietyBonuses.Count <= 0)
                return;
        
            var totalBonus = GetTotalBonus(mealVarietyBonuses);
            string[] lines = __result.Split(Environment.NewLine);
            bool changesMade = false;

            for (int i = 0; i < lines.Length; i++)
            {
                var line = lines[i];
        
                foreach (var foodCategory in ValidFoodCategories)
                {
                    if (line.Contains(Lang.Get("foodcategory-" + foodCategory.ToString().ToLowerInvariant())))
                    {
                        var bonus = GetFoodCategoryBonus(mealVarietyBonuses, foodCategory);

                        if (bonus + totalBonus > 0)
                        {
                            lines[i] = $"{line} +{Math.Round(GetSatietyMultiplier(foodCategory, bonus, totalBonus) * 100f, 1)}%";

                            changesMade = true;
                        }
                    }
                }
            }
        
            if (changesMade)
            {
                __result = string.Join(Environment.NewLine, lines);
            }
        }
    }
}
