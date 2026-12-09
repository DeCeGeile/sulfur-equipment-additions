using System;
using System.Collections.Generic;
using HarmonyLib;
using I2.Loc;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Items;

namespace SulfurEquipmentAdditions;

internal static class CustomItems
{
    private static readonly Dictionary<ItemId, ItemDefinition> Definitions = new();
    private static readonly Dictionary<string, string> TooltipTerms = new(StringComparer.Ordinal);
    private static ItemDatabase database;
    internal static IReadOnlyCollection<ItemDefinition> Registered => Definitions.Values;

    internal static ItemDefinition Get(ItemId id) => Definitions.TryGetValue(id, out var item) ? item : null;

    internal static bool IsEquipped(GameManager game, ItemDefinition definition, InventorySlot excludedSlot = InventorySlot.None)
    {
        if (definition == null || game.EquipmentManager == null)
            return false;

        foreach (var entry in game.EquipmentManager.EquippedItems)
        {
            if (entry.Key != excludedSlot && IsPassiveSlot(entry.Key)
                && entry.Value != null && ReferenceEquals(entry.Value.itemDefinition, definition))
                return true;
        }
        return false;
    }

    internal static bool IsPassiveSlot(InventorySlot slot) =>
        slot is InventorySlot.PassiveEnhancement0 or InventorySlot.PassiveEnhancement1
            or InventorySlot.PassiveEnhancement2 or InventorySlot.PassiveEnhancement3;

    internal static void Register(ItemId id, string assetName, ItemDefinition cached, Func<ItemDefinition> create)
    {
        var items = database.GetRawList();
        if (cached != null && ReferenceEquals(Get(id), cached) && items.Contains(cached))
            return;

        foreach (var item in items)
        {
            if (item != null && !ReferenceEquals(item, cached) && (item.id == id || item.name == assetName))
            {
                EquipmentAdditionsPlugin.Log.LogError($"Cannot register {assetName}. Item ID {id.value} or asset name is already in use.");
                return;
            }
        }

        try
        {
            var item = cached != null ? cached : create();
            if (!items.Contains(item))
                items.Add(item);
            Definitions[id] = item;
            string key = "Items/" + assetName;
            TooltipTerms[key] = item.displayName;
            TooltipTerms[key + "_description"] = item.description;
            TooltipTerms[key + "_flavor"] = item.flavor;
            EquipmentAdditionsPlugin.Log.LogInfo($"Registered {item.displayName} (item ID {id.value}).");
        }
        catch (Exception exception)
        {
            EquipmentAdditionsPlugin.Log.LogError(exception);
        }
    }

    [HarmonyPatch(typeof(ItemDatabase), nameof(ItemDatabase.InitRuntime))]
    private static class RegisterItems
    {
        [HarmonyPriority(Priority.Last)]
        private static void Prefix(ItemDatabase __instance)
        {
            if (!ReferenceEquals(database, __instance))
            {
                Definitions.Clear();
                TooltipTerms.Clear();
                database = __instance;
            }

            Bandolier.Register();
            ThirdEye.Register();
            Towel.Register();
        }
    }

    // The game's indexer treats an ID as a list offset. Appended custom definitions
    // need an explicit lookup and must never resolve at their incidental list offset.
    [HarmonyPatch(typeof(ItemDatabase), "Item", MethodType.Getter)]
    private static class LookupItem
    {
        private static bool Prefix(ItemDatabase __instance, ItemId id, ref ItemDefinition __result)
        {
            if (!ReferenceEquals(database, __instance) || !Definitions.TryGetValue(id, out var item))
                return true;

            __result = item;
            return false;
        }

        private static void Postfix(ItemId id, ref ItemDefinition __result)
        {
            if (__result != null && id != __result.id && ReferenceEquals(__result, Get(__result.id)))
                __result = null;
        }
    }

    [HarmonyPatch(typeof(LocalizationManager), nameof(LocalizationManager.TryGetTranslation))]
    private static class LocalizedTooltips
    {
        private static bool Prefix(string Term, ref string Translation, ref bool __result)
        {
            if (Term == null || !TooltipTerms.TryGetValue(Term, out var text))
                return true;

            Translation = text;
            __result = true;
            return false;
        }
    }
}
