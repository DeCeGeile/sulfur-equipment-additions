using System.Collections.Generic;
using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Items;

namespace SulfurEquipmentAdditions;

internal static class AccessoryLoot
{
    // Some tables are shared assets, or are combined into other pools later.
    // Include custom accessories for this roll without modifying the shared list.
    private static List<LootEntry> IncludeAccessories(LootTable table, bool usesIntegerWeights = true)
    {
        if (CustomItems.Registered.Count == 0 || table == null || table.entries == null)
            return null;

        var original = table.entries;
        float weight = 0f;
        int baseItemCount = 0;
        ItemDefinition baseItem = null;
        foreach (var entry in original)
        {
            var item = entry.lootItem;
            if (item == null || CustomItems.Get(item.id) != null)
                continue;
            baseItemCount++;
            baseItem = item;
            float entryWeight = usesIntegerWeights ? (int)entry.lootWeight : entry.lootWeight;
            if (item.slotType == SlotType.PassiveEnhancements && entryWeight > weight
                && !float.IsInfinity(entryWeight) && item.AllowedInGame)
                weight = entryWeight;
        }
        // Keep the dedicated Oxygen Tank drop, while allowing tanks in mixed loot pools.
        bool singleItemPool = baseItemCount == 1;
        if (weight == 0f || (singleItemPool && baseItem.id == ItemIds.Item_ScubaTank))
            return null;

        List<LootEntry> rollEntries = null;
        foreach (var accessory in CustomItems.Registered)
        {
            // Keep the existing Bandolier odds in single-item pools such as the Sheriff's Badge.
            if (accessory.slotType != SlotType.PassiveEnhancements ||
                (singleItemPool && !ReferenceEquals(accessory, Bandolier.Definition)) ||
                original.Exists(entry => entry.lootItem != null && entry.lootItem.id == accessory.id))
                continue;

            rollEntries ??= new List<LootEntry>(original);
            rollEntries.Add(new LootEntry { lootItem = accessory, lootWeight = weight });
        }
        if (rollEntries == null)
            return null;

        table.entries = rollEntries;
        return original;
    }

    [HarmonyPatch(typeof(LootManager), nameof(LootManager.SelectItemsFromTable))]
    private static class LootManagerRoll
    {
        private static void Prefix(LootTable lootTable, out List<LootEntry> __state) =>
            __state = IncludeAccessories(lootTable);

        private static void Finalizer(LootTable lootTable, List<LootEntry> __state)
        {
            if (__state != null)
                lootTable.entries = __state;
        }
    }

    [HarmonyPatch(typeof(LootTable), nameof(LootTable.SelectOneItem))]
    private static class DirectRoll
    {
        private static void Prefix(LootTable __instance, out List<LootEntry> __state) =>
            __state = IncludeAccessories(__instance, usesIntegerWeights: false);

        private static void Finalizer(LootTable __instance, List<LootEntry> __state)
        {
            if (__state != null)
                __instance.entries = __state;
        }
    }

    [HarmonyPatch(typeof(CardReward), nameof(CardReward.InitializeGenericAvailableList))]
    private static class RewardCardPool
    {
        private static void Prefix(CardReward __instance, out List<LootEntry> __state) =>
            __state = __instance.rewardType == CardRewardType.SpawnFromLootTable
                ? IncludeAccessories(__instance.lootTable)
                : null;

        private static void Finalizer(CardReward __instance, List<LootEntry> __state)
        {
            if (__state != null)
                __instance.lootTable.entries = __state;
        }
    }
}
