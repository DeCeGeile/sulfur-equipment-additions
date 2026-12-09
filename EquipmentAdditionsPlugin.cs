using System;
using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

namespace SulfurEquipmentAdditions;

[BepInPlugin(PluginId, "SULFUR Equipment Additions", "0.3.3")]
[BepInProcess("Sulfur.exe")]
public sealed class EquipmentAdditionsPlugin : BaseUnityPlugin
{
    private const string PluginId = "decegeile.sulfur.equipmentadditions";

    internal static ManualLogSource Log { get; private set; }

    private void Awake()
    {
        Log = Logger;
        var harmony = new Harmony(PluginId);
        try
        {
            TestShopStock.Enabled = Config.Bind("Testing", "StockCustomItemsAtRalphie", false,
                "Include one of each item from SULFUR Equipment Additions when Ralphie's Church shop restocks.");
            harmony.PatchAll(typeof(EquipmentAdditionsPlugin).Assembly);
        }
        catch (Exception error)
        {
            Logger.LogError($"Equipment Additions initialization failed.{Environment.NewLine}{error}");
            harmony.UnpatchSelf();
        }
    }
}
