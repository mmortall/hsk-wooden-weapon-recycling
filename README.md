# Wooden Weapon Recycling (HSK)

[Описание и установка на русском](README.ru.md)

A standalone XML add-on for RimWorld 1.7 with Hardcore SK. It adds recycling orders for selected wooden weapons and recovers firewood when HSK smelts a spear.

## Install

1. Download the ZIP from [Releases](https://github.com/mmortall/hsk-wooden-weapon-recycling/releases).
2. Extract the `HSK-WoodenWeaponRecycling` folder into RimWorld's `Mods` folder.
3. Enable **Wooden Weapon Recycling (HSK)** after **Core SK** and **Core SK - Core Module**.

Recipes are available in English and Russian.

## Recipes

The hand sawmill unlocks firewood orders with HSK research `Craft_0`. The kiln unlocks charcoal orders with `Craft_B1`.

| Weapon | Firewood or charcoal | Recovered parts |
| --- | --- | --- |
| Club, short bow, recurve bow | 3 firewood or 1 charcoal | |
| Greatbow | 4 firewood or 2 charcoal | 1 primitive component |
| Crossbow, arbalest, Scorpion crossbow | 4 firewood or 2 charcoal | 1 primitive component, with conditional industrial salvage |
| Crude shield | 2 firewood or 1 charcoal | |
| Kite shield | 4 firewood or 2 charcoal | |

Crossbow recycling also returns 1 industrial component when each of the three supported crossbow models costs more than one industrial component to craft. HSK More Balance can add these costs.

HSK determines the materials each weapon can be made from. Supported weapon models work with their allowed wood variants, including bamboo and redwood.

For spears, use the standard HSK weapon-smelting order. It retains HSK's recovery of the original metal and also returns generic firewood from the shaft. HSK's normal smelting rules determine the final quantities.

## In-game validation

Version 1.1.0 was tested on RimWorld 1.7.5028 rev893 with HSK in a separate Russian-language save. All six woodworking orders completed. A bamboo short bow yielded 1 charcoal. A redwood crossbow yielded 4 firewood and both components in a profile with HSK More Balance. Two intact copper spears yielded 4 copper and 1 firewood each. A spear at half condition yielded 2 copper and 1 firewood. For 1.1.1, the industrial salvage condition was checked against base and modified crafting costs using XML fixtures.

## Credits

The add-on is by **mmortall**. [Hardcore SK](https://github.com/HardcoreSK/Hardcore-SK) provides the underlying weapons, materials, workstations, and smelting behavior. RimWorld is by Ludeon Studios.
