using HarmonyLib;
using MealIngredientVarietyBonus.Config;
using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Server;
using Vintagestory.Client.NoObf;

using static MealIngredientVarietyBonus.Helpers.MIVBKeys;

namespace MealIngredientVarietyBonus;

public class Core : ModSystem
{
    private const string ModId = "mealingredientvarietybonus";

    private const string ConfigFileName = "mealingredientvarietybonus-configuration.json";

    private Harmony? harmony;

    public override void Start(ICoreAPI api)
    {
        this.harmony = new Harmony(ModId);

        if (api.Side == EnumAppSide.Server
            || (api is ClientCoreAPI capi && !capi.IsSinglePlayer))
        {
            LoadConfig(api);
            this.harmony.PatchCategory("universal");
        }
    }

    private static void LoadConfig(ICoreAPI api)
    {
        MIVBConfig? config;

        try
        {
            config = api.LoadModConfig<MIVBConfig>(ConfigFileName);

            if (config == null)
            {
                config = new MIVBConfig();

                api.StoreModConfig(config, ConfigFileName);
            }
        }
        catch (Exception)
        {
            config = new MIVBConfig();
        }

        if (api.Side == EnumAppSide.Server)
            LoadConfigServerSide(api, config);

        else if (api.Side == EnumAppSide.Client)
            LoadConfigClientSide(api, config);
    }

    public override void Dispose()
    {
        this.harmony?.UnpatchAll(ModId);

        MIVBConfig.ClearInstance();

        MIVBClassesConfig.ClearInstance();
    }

    #region Server
    public override void StartServerSide(ICoreServerAPI api)
    {
        LoadMealClasses(api);

        this.harmony?.PatchCategory("server");
    }

    private void LoadMealClasses(ICoreServerAPI api)
    {
        MIVBClassesConfig? classesConfig = null;

        try
        {
            classesConfig = api.Assets.Get<MIVBClassesConfig>(ModId + ":config/meal-classes.json");

            if (classesConfig == null)
                throw new Exception("Classes Config was null!");
        }
        catch(Exception e)
        {
            Mod.Logger.Error($"There was an Error loading-in meal classes: {Environment.NewLine}{e}");
        }

        classesConfig ??= new();

        MIVBClassesConfig.SetInstance(classesConfig);
    }

    private static void LoadConfigServerSide(ICoreAPI api, MIVBConfig config)
    {
        api.World.Config.SetFloat(TotalVarietyBonusMulWorldConfigKey, config.TotalBonusMultiplier);

        foreach (var kvp in config.FoodCategoryBonusMultipliers)
            api.World.Config.SetFloat(GetFoodCategoryVarietyBonusMulWorldConfigKey(kvp.Key), kvp.Value);

        api.World.Config.SetBool(ShowBonusInUIWorldConfigKey, config.ShowBonusInUI);

        MIVBConfig.SetInstance(config);
    }
    #endregion

    #region Client
    public override void StartClientSide(ICoreClientAPI api)
    {
        if (MIVBConfig.GetShowBonusInUI())
            this.harmony?.PatchCategory("client");
    }

    private static void LoadConfigClientSide(ICoreAPI api, MIVBConfig config) => MIVBConfig.LoadFromServer(api, config);
    #endregion

    public static void Print(object obj) => Console.WriteLine($"[{ModId.ToUpper()}]: {obj}");
}
