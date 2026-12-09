using System.Collections.Generic;
using BepInEx.Configuration;
using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Items;
using PerfectRandom.Sulfur.Core.Units;

namespace SulfurEquipmentAdditions;

[HarmonyPatch(typeof(ShopKeeper), "VendorTableWithExpansions", MethodType.Getter)]
internal static class TestShopStock
{
    internal static ConfigEntry<bool> Enabled { get; set; }

    private static void Postfix(ShopKeeper __instance, VendorTable __result)
    {
        if (Enabled?.Value != true || __result == null || !__instance.InChurch)
            return;

        var npc = __instance.Npc;
        if (npc == null || npc.unitSO == null || npc.unitSO.id != UnitIds.CongregationRepairman)
            return;

        // The getter builds a new table for this roll. Its fixed stock is separate from the random slots.
        foreach (var definition in CustomItems.Registered)
        {
            var fixedStock = __result.alwaysAvailable ??= new List<ItemDefinition>();
            if (!fixedStock.Exists(item => item != null && item.id == definition.id))
                fixedStock.Add(definition);
        }
    }
}
