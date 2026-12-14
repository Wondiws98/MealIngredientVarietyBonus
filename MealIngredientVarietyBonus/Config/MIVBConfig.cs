using Newtonsoft.Json;
using System.Collections.Generic;
using Vintagestory.API.Common;

using static MealIngredientVarietyBonus.Helpers.MIVBKeys;
using static MealIngredientVarietyBonus.Helpers.MIVBHelper;

namespace MealIngredientVarietyBonus.Config;

public class MIVBConfig
{
    #region Instance
    private static MIVBConfig _instance = new();

    public static void SetInstance(MIVBConfig instance) => _instance = instance;

    public static void ClearInstance() => _instance = new();

    public static float GetTotalBonus() => _instance.TotalBonusMultiplier;

    public static float GetFoodCategoryBonus(EnumFoodCategory foodCategory) => _instance.FoodCategoryBonusMultipliers.GetValueOrDefault(foodCategory, 0.0f);

    public static bool GetShowBonusInUI() => _instance.ShowBonusInUI;

    public static void LoadFromServer(ICoreAPI api, MIVBConfig config)
    {
        config.TotalBonusMultiplier = api.World.Config.GetFloat(TotalVarietyBonusMulWorldConfigKey, 0.0f);

        foreach (var foodCategory in ValidFoodCategories)
            config.FoodCategoryBonusMultipliers[foodCategory] = api.World.Config.GetFloat(GetFoodCategoryVarietyBonusMulWorldConfigKey(foodCategory));

        config.ShowBonusInUI = config.ShowBonusInUI && api.World.Config.GetBool(ShowBonusInUIWorldConfigKey, true);

        SetInstance(config);
    }
    #endregion

    public const float DefaultTotalBonusMultiplier = 0.05f;

    public static readonly Dictionary<EnumFoodCategory, float> DefaultFoodCategoryBonusMultipliers = new()
    {
        {EnumFoodCategory.Fruit, 0.05f},
        {EnumFoodCategory.Vegetable, 0.05f},
        {EnumFoodCategory.Protein, 0.05f},
        {EnumFoodCategory.Grain, 0.05f},
        {EnumFoodCategory.Dairy, 0.05f}
    };

    public const bool DefaultShowBonusInUI = true;

    [JsonProperty("totalBonusMultiplier")]
    public float TotalBonusMultiplier = DefaultTotalBonusMultiplier;

    [JsonProperty("foodCategoryBonusMultipliers")]
    public Dictionary<EnumFoodCategory, float> FoodCategoryBonusMultipliers = DefaultFoodCategoryBonusMultipliers;

    [JsonProperty("showBonusInUI")]
    public bool ShowBonusInUI = DefaultShowBonusInUI;
}
