using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Items;
using UnityEngine;

namespace SulfurEquipmentAdditions;

internal static class Bandolier
{
    private const string AssetName = "Item_DeCeGeile_Bandolier";
    // This ID is serialized in saves. Keep it stable between releases.
    private static readonly ItemId Id = new(18427);
    internal const float ReloadMultiplier = 1.30f;
    private static ItemDefinition itemAsset;
    internal static ItemDefinition Definition => CustomItems.Get(Id);

    internal static void Register() =>
        CustomItems.Register(Id, AssetName, itemAsset, () => itemAsset = AccessoryDefinition.Create(
            Id, AssetName, "Bandolier", "Increases Reload Speed by 30%.", "The famous bandolier worn by B. Grundy himself!",
            "SulfurEquipmentAdditions.Bandolier.png", new Vector2Int(2, 2), basePrice: 2000));
}
