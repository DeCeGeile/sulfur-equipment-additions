using System.Collections.Generic;
using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.CharacterStats;
using PerfectRandom.Sulfur.Core.Items;
using PerfectRandom.Sulfur.Core.Stats;
using UnityEngine;

namespace SulfurEquipmentAdditions;

internal static class Towel
{
    private const string AssetName = "Item_DeCeGeile_Towel";
    private const string Flavor = "Any hoopy frood should know where their towel is.";
    private const int ResistanceBonus = 25;
    private const int ArmorBonus = 5;
    // Keep the saved item ID stable and use one modifier source for all worn copies.
    private static readonly ItemId Id = new(18429);
    private static readonly uint SharedSource = Id.AsGlobalId(byte.MaxValue);
    private static ItemDefinition itemAsset;

    internal static void Register() =>
        CustomItems.Register(Id, AssetName, itemAsset, () => itemAsset = CreateDefinition());

    private static ItemDefinition CreateDefinition()
    {
        var effect = $"+{ResistanceBonus} Fire, Frost, and Poison Resistance, +{ArmorBonus} Armor.";
        var item = AccessoryDefinition.Create(Id, AssetName, "Towel", effect, Flavor,
            "SulfurEquipmentAdditions.Towel.png", new Vector2Int(2, 1), basePrice: 5000);
        item.modifiersOnEquipNew.AddRange(new[]
        {
            new ModifierContainer { attribute = EntityAttributes.Resistance_Fire, modType = StatModType.Flat, value = ResistanceBonus },
            new ModifierContainer { attribute = EntityAttributes.Resistance_Frost, modType = StatModType.Flat, value = ResistanceBonus },
            new ModifierContainer { attribute = EntityAttributes.Resistance_Poison, modType = StatModType.Flat, value = ResistanceBonus },
            new ModifierContainer { attribute = EntityAttributes.Resistance_Armor, modType = StatModType.Flat, value = ArmorBonus }
        });
        return item;
    }

    private static bool IsTowelEquipSource(List<ModifierContainer> modifiers, uint sourceId, out InventorySlot slot)
    {
        var source = new GlobalId { fullUniqueId = sourceId };
        slot = (InventorySlot)source.unique;
        var towel = CustomItems.Get(Id);
        return towel != null && source.GetItemId() == Id && CustomItems.IsPassiveSlot(slot)
            && ReferenceEquals(modifiers, towel.modifiersOnEquipNew);
    }

    [HarmonyPatch(typeof(EntityStats), nameof(EntityStats.AddModifiersFromList))]
    private static class AddEquipmentModifiers
    {
        private static void Prefix(EntityStats __instance, List<ModifierContainer> modifiersList, ref uint sourceId)
        {
            if (!IsTowelEquipSource(modifiersList, sourceId, out _))
                return;

            // Replacing the shared source makes repeated equip or stat restoration idempotent.
            foreach (var modifier in modifiersList)
                __instance.RemoveModifier(modifier.attribute, SharedSource);
            sourceId = SharedSource;
        }
    }

    [HarmonyPatch(typeof(EntityStats), nameof(EntityStats.RemoveModifiersFromList))]
    private static class RemoveEquipmentModifiers
    {
        private static bool Prefix(EntityStats __instance, List<ModifierContainer> modifiersList, ref uint sourceId)
        {
            if (!IsTowelEquipSource(modifiersList, sourceId, out var slot))
                return true;

            // The changing item is still in the equipped list when the game removes its modifiers.
            var game = StaticInstance<GameManager>.Instance;
            if (game != null && game.PlayerUnit?.Stats == __instance && CustomItems.IsEquipped(game, CustomItems.Get(Id), slot))
                return false;

            sourceId = SharedSource;
            return true;
        }
    }
}
