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

**+25 Fire, Frost, and Poison Resistance and +5 Armor.** The bonuses use SULFUR's native stats, so the three resistances help against both matching damage and status buildup.

> Any hoopy frood should know where their towel is.

## Requirements

- **SULFUR on Steam for Windows** and **BepInEx 5 for Unity Mono (x64)**. The SULFUR BepInEx pack includes HarmonyX. [SULFUR BepInEx pack](https://thunderstore.io/c/sulfur/p/BepInEx/BepInExPack/)
- For building from source, use a .NET SDK and your local SULFUR and BepInEx files. The project targets `netstandard2.1` and builds with the .NET 10 SDK.

## Installation

1. Install BepInEx 5 and launch SULFUR once to confirm that the loader starts.
2. Build `SulfurEquipmentAdditions.dll` using the [instructions below](#build-from-source).
3. Copy the DLL to `BepInEx/plugins/SulfurEquipmentAdditions/` in the SULFUR install. If you use a mod manager, install it in the active BepInEx profile and launch the modded game. To update, replace the previous copy of the DLL.
4. Launch SULFUR. Look for `Registered Bandolier`, `Registered Third Eye`, and `Registered Towel` in `BepInEx/LogOutput.log` to confirm that all three registered. The sprites are included in the DLL.

## Loot and test shop

The three accessories roll in shared pools that already contain passive equipment. Each matches the highest eligible vanilla accessory weight in that pool. The Sheriff's Badge loose-loot pool is a 50/50 draw between the badge and Bandolier. The dedicated Oxygen Tank drop stays guaranteed.

For quick testing, close the game and edit `BepInEx/config/decegeile.sulfur.equipmentadditions.cfg`, which is created on the first launch with the mod.

```ini
[Testing]
StockCustomItemsAtRalphie = true
```

This puts one of each mod accessory in Ralphie's regular shop at the Church when its stock rerolls. The setting defaults to `false`. After changing it, restart SULFUR and reroll the shop if it still shows cached stock.

Accessories use fixed item IDs in saves. Keep the plugin installed when loading and saving a run whose mod accessories you want to retain.

## Build from source

Run the Release build from the repository root in PowerShell.

```powershell
dotnet build .\SulfurEquipmentAdditions.csproj -c Release
```

The project defaults to Steam's standard Windows library. For a different library, point `GameDir` to the folder containing `Sulfur.exe`.

```powershell
dotnet build .\SulfurEquipmentAdditions.csproj -c Release -p:GameDir="D:\SteamLibrary\steamapps\common\SULFUR"
```

Set `BepInExDir` to the profile's `BepInEx` folder if it lives separately from the game. A Release build copies the DLL to `../Sulfur/latest/` by default. Pass `-p:PackageDir=./latest` to put it in a local `latest` folder instead.

## Source map

- [Bandolier.cs](Bandolier.cs), [ThirdEye.cs](ThirdEye.cs), and [Towel.cs](Towel.cs) define the items and their bonuses. [BandolierReload.cs](BandolierReload.cs) applies Bandolier's effect during reloads.
- [CustomItems.cs](CustomItems.cs) registers items and provides their tooltip text.
- [AccessoryLoot.cs](AccessoryLoot.cs) handles loot weights. [TestShopStock.cs](TestShopStock.cs) adds the optional Church shop stock.
