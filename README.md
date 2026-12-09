# SULFUR Equipment Additions

A BepInEx 5 mod that adds three passive accessories to **SULFUR**. Equip them in the passive equipment slots and find them in existing loot pools that already contain accessories. Each accessory's bonus applies once when equipped.

## Accessories

| Accessory | Inventory size | Base buy price | Sell value when looted |
| --- | --- | ---: | ---: |
| Bandolier | 2×2 | 2,000 SULF | 1,000 SULF |
| Third Eye | 1×1 | 4,000 SULF | 2,000 SULF |
| Towel | 2×1 | 5,000 SULF | 2,500 SULF |

### Bandolier

**Increases reload speed by 30%.** The bonus multiplies the weapon's current reload speed, including any existing weapon bonuses.

> The famous bandolier worn by B. Grundy himself!

### Third Eye

**Increases ranged headshot damage by 100%.** The bonus also applies to eye hits and doubles damage after any existing headshot multiplier.

> Sees the secrets of the universe, including how to absolutely dome your enemies.

### Towel

**+25 Fire, Frost, and Poison Resistance and +5 Armor.**

> Any hoopy frood should know where their towel is.

## Requirements

- **SULFUR on Steam for Windows** and **BepInEx 5 for Unity Mono (x64)**. The SULFUR BepInEx pack includes HarmonyX. [SULFUR BepInEx pack](https://thunderstore.io/c/sulfur/p/BepInEx/BepInExPack/)

## Installation

1. Install BepInEx 5 and launch SULFUR once to confirm that the loader starts.
2. Download `SulfurEquipmentAdditions.dll` under Assets on the [latest release](https://github.com/DeCeGeile/sulfur-equipment-additions/releases/latest).
3. Copy the DLL to `BepInEx/plugins/SulfurEquipmentAdditions/` in the SULFUR install. If you use a mod manager, install it in the active BepInEx profile and launch the modded game. To update, replace the previous copy of the DLL.
4. Launch SULFUR. The sprites are included in the DLL.

### Check the BepInEx log

Open `BepInEx/LogOutput.log` in your SULFUR install or your mod manager's active profile. Search for `SULFUR Equipment Additions`. A successful registration prints one info line, `Registered all 3 accessories.` A failure prints an error summary with the failed item or initialization step, the cause, and a stack trace.

## Loot and test shop

All three accessories are distributed into existing loot pools.

For quick testing, set `StockCustomItemsAtRalphie = true` under `[Testing]` in `BepInEx/config/decegeile.sulfur.equipmentadditions.cfg`, then restart SULFUR and reroll Ralphie's shop at the Church.

## Saves

Accessories use fixed item IDs in saves. Keep the plugin installed when loading and saving a run whose mod accessories you want to retain.

## Source map

- [Bandolier.cs](Bandolier.cs), [ThirdEye.cs](ThirdEye.cs), and [Towel.cs](Towel.cs) define the items and their bonuses. [BandolierReload.cs](BandolierReload.cs) applies Bandolier's effect during reloads.
- [CustomItems.cs](CustomItems.cs) registers items and provides their tooltip text.
- [AccessoryLoot.cs](AccessoryLoot.cs) handles loot weights. [TestShopStock.cs](TestShopStock.cs) adds the optional Church shop stock.
