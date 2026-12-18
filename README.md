# Wooden Weapon Recycling (HSK)

[Инструкция на русском](README.ru.md)

Extract HSK-WoodenWeaponRecycling from [Releases](https://github.com/mmortall/hsk-wooden-weapon-recycling/releases) into RimWorld/Mods. For RimWorld 1.7, enable Harmony, Core SK and Core SK - Core Module. Load this mod after them and HSK More Balance if installed. Version 1.3.0 requires the included Assemblies folder.

## Orders

- **Hand sawmill → Bills → Add bill → Dismantle wooden items** requires Craft_0. Recover 25% of the wood cost rounded down, plus 1–4 firewood. A kite shield made with 50 bamboo planks returns 12 bamboo planks and 4 firewood.
- **Kiln → Bills → Add bill → Char wooden items** requires Craft_B1. Receive charcoal equal to half the wood cost, rounded down: a 60-wood short bow gives 30. No wood survives.
- Use **Details** to select items, quality and hit points. Clear all first to make a shield-only bill. Existing orders retain their earlier yields. Create a new sawmill bill to recover wood.

Clubs, short bows, recurve bows, greatbows, three crossbow models, crude shields and kite shields start enabled. Other eligible items require opt-in. Allowing everything includes valuables and tents. Fabric, leather and shield metal are lost.

Both orders recover one component of each primitive or industrial type costing more than one for that model. Yields use current definition costs and the item's material, regardless of condition. Fixed wood costs also count, including 20 logs on a rimmed shield. Eligible items are finished portable goods. Raw materials, buildings, unfinished items and entirely metal shields are excluded. Kartonium items can only be charred: the sawmill order skips them. Spears retain standard HSK smelting with additional firewood from the shaft.

## Build

Run `dotnet build Source/WWR.csproj -c Release -p:GameDir="PATH_TO_RIMWORLD"` with .NET 10 SDK and Harmony in Mods/Harmony. Copy WWR.dll from Source/bin/Release/net10.0 to Assemblies.

## Credits

The add-on is by **mmortall**. [Hardcore SK](https://github.com/HardcoreSK/Hardcore-SK) provides the underlying items, materials, workstations and smelting behavior. RimWorld is by Ludeon Studios.
