using Newtonsoft.Json;

namespace MealIngredientVarietyBonus.Config;

public class MIVBClassesConfig
{
    #region Instance
    private static MIVBClassesConfig _instance = new();

    public static void SetInstance(MIVBClassesConfig instance) => _instance = instance;

    public static void ClearInstance() => _instance = new();

    public static string[] GetMealClasses() => _instance.MealClasses;
    #endregion

    public static readonly string[] DefaultMealClasses = [
            "BlockMeal",
            "BlockCookedContainer",
            "BlockPie",
            "BlockCrock"
        ];

    [JsonProperty("mealClasses")]
    public string[] MealClasses = DefaultMealClasses;
}
