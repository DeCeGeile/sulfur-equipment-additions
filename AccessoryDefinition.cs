using System;
using System.Collections.Generic;
using System.IO;
using PerfectRandom.Sulfur.Core;
using PerfectRandom.Sulfur.Core.Items;
using PerfectRandom.Sulfur.Core.Stats;
using UnityEngine;

namespace SulfurEquipmentAdditions;

internal static class AccessoryDefinition
{
    internal static ItemDefinition Create(ItemId id, string assetName, string displayName, string effect, string flavor,
        string iconResource, Vector2Int inventorySize, int basePrice)
    {
        var sprite = LoadIcon(assetName, iconResource);
        var item = ScriptableObject.CreateInstance<ItemDefinition>();
        item.name = assetName;
        item.id = id;
        item.displayName = displayName;
        item.hasCustomDescription = true;
        item.description = effect;
        item.flavor = flavor;
        item.excludeFromLocalization = true;
        item.artwork = sprite;
        item.useType = UseType.Equippable;
        item.slotType = SlotType.PassiveEnhancements;
        item.inventorySize = inventorySize;
        item.itemQuality = ItemQuality.Rare;
        item.basePrice = basePrice;
        item.maxDurability = 0f;
        item.modifiersOnEquipNew = new List<ModifierContainer>();
        item.modifiersOnInventoryNew = new List<ModifierContainer>();
        item.modifiersOnAttachToItem = new List<ItemModifierContainer>();
        item.valueChangeOnItemConsume = new List<ItemConsumeContainer>();
        item.removeStatusOnConsume = new List<EntityAttributes>();
        item.addStatusOnConsume = new List<ApplyStatusContainer>();
        item.buffsOnConsume = new List<BuffDefinition>();
        item.resourceOnConsume = new List<WorldResourceModifierContainer>();
        item.baseAttributes = new List<ItemAttributeContainer>();
        return item;
    }

    private static Sprite LoadIcon(string assetName, string resourceName)
    {
        using var stream = typeof(AccessoryDefinition).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException($"The icon resource {resourceName} is missing from the plugin.");
        using var bytes = new MemoryStream();
        stream.CopyTo(bytes);
        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, mipChain: false)
        {
            name = assetName,
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };
        if (!texture.LoadImage(bytes.ToArray(), markNonReadable: true))
        {
            UnityEngine.Object.Destroy(texture);
            throw new InvalidOperationException($"The icon resource {resourceName} could not be decoded.");
        }

        var sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        sprite.name = assetName;
        return sprite;
    }
}
