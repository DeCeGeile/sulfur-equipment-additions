using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using I2.Loc;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Items;
using Environment = System.Environment;

namespace SulfurEquipmentAdditions;

internal static class CustomItems
{
    private static readonly Dictionary<ItemId, ItemDefinition> Definitions = new();
    private static readonly Dictionary<string, string> TooltipTerms = new(StringComparer.Ordinal);
    private static readonly (string Name, Action Register)[] Registrations =
    {
        ("Bandolier", Bandolier.Register),
        ("Third Eye", ThirdEye.Register),
        ("Towel", Towel.Register)
    };
    private static ItemDatabase database;
    private static bool registrationComplete;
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
        foreach (var item in items)
        {
            if (item != null && !ReferenceEquals(item, cached) && (item.id == id || item.name == assetName))
            {
                throw new InvalidOperationException(
                    $"Cannot register '{assetName}' (item ID {id.value}). Conflicts with '{item.name}' (item ID {item.id.value}).");
            }
        }

        var definition = cached != null ? cached : create();
        if (!items.Contains(definition))
            items.Add(definition);
        Definitions[id] = definition;
        string key = "Items/" + assetName;
        TooltipTerms[key] = definition.displayName;
        TooltipTerms[key + "_description"] = definition.description;
        TooltipTerms[key + "_flavor"] = definition.flavor;
    }

    [HarmonyPatch(typeof(ItemDatabase), nameof(ItemDatabase.InitRuntime))]
    private static class RegisterItems
    {
        [HarmonyPriority(Priority.Last)]
        private static void Prefix(ItemDatabase __instance, out List<string> __state)
        {
            __state = null;
            if (ReferenceEquals(database, __instance) && registrationComplete &&
                Definitions.Values.All(__instance.GetRawList().Contains))
                return;

            database = __instance;
            registrationComplete = false;
            Definitions.Clear();
            TooltipTerms.Clear();
            __state = new List<string>();
            foreach (var (name, register) in Registrations)
            {
                try
                {
                    register();
                }
                catch (Exception error)
                {
                    __state.Add($"Failed to register {name}.{Environment.NewLine}{error}");
                }
            }
        }

        private static void Finalizer(List<string> __state, Exception __exception)
        {
            if (__exception != null)
            {
                registrationComplete = false;
                __state ??= new List<string>();
                __state.Add($"SULFUR item database initialization failed.{Environment.NewLine}{__exception}");
            }
            if (__state == null)
                return;

            if (__state.Count == 0)
            {
                registrationComplete = true;
                EquipmentAdditionsPlugin.Log.LogInfo($"Registered all {Registrations.Length} accessories.");
                return;
            }

            string details = string.Join(Environment.NewLine + Environment.NewLine, __state);
            EquipmentAdditionsPlugin.Log.LogError($"Accessory registration failed.{Environment.NewLine}{details}");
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
