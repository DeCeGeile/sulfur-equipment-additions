using HarmonyLib;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Items;
using PerfectRandom.Sulfur.Core.Units;
using UnityEngine;

namespace SulfurEquipmentAdditions;

internal static class ThirdEye
{
    private const string AssetName = "Item_DeCeGeile_ThirdEye";
    // This ID is serialized in saves. Keep it stable between releases.
    private static readonly ItemId Id = new(18428);
    private const float HeadshotMultiplier = 2f;
    private static ItemDefinition itemAsset;

    internal static void Register() =>
        CustomItems.Register(Id, AssetName, itemAsset, () => itemAsset = AccessoryDefinition.Create(
            Id, AssetName, "Third Eye", "Increases headshot damage by 100%",
            "Sees the secrets of the universe, including how to absolutely dome your enemies.",
            "SulfurEquipmentAdditions.ThirdEye.png", new Vector2Int(1, 1), basePrice: 4000));

    [HarmonyPatch(typeof(Unit), "GetHitboxColliderMultiplier")]
    private static class HeadshotDamage
    {
        private static void Prefix(ref DamageSourceData sourceData, Hitmesh.Data hitbox)
        {
            if (sourceData.melee || sourceData.sourceUnit == null ||
                hitbox.shapeId.part is not (HitboxColliders.Parts.Head or HitboxColliders.Parts.Eye))
                return;

            var game = StaticInstance<GameManager>.Instance;
            if (game == null || game.PlayerUnit != sourceData.sourceUnit || !CustomItems.IsEquipped(game, CustomItems.Get(Id)))
                return;

            // Vanilla uses zero as the sentinel for no existing headshot multiplier.
            float current = sourceData.states.increaseHeadshotDamage;
            sourceData.states.increaseHeadshotDamage = current == 0f ? HeadshotMultiplier : current * HeadshotMultiplier;
        }
    }
}
