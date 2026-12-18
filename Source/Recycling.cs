using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;

namespace HSKWWR;

// Ingredient restrictions stay in force even after "Allow all" in bill details.
public sealed class WoodFilter : ThingFilter
{
    public override bool Allows(Thing t) => base.Allows(t) && Recycling.Material(t).count >= 4;
}

// Charring also takes cartonium items: they burn into charcoal, though dismantling does not recover cartonium.
public sealed class CharFilter : ThingFilter
{
    public override bool Allows(Thing t) => base.Allows(t) && Recycling.Material(t, true).count >= 4;
}

[StaticConstructorOnStartup]
public static class Recycling
{
    static bool Wood(ThingDef d, bool charring = false) => d?.stuffProps?.categories?.Any(c => c.defName is "WoodLogs" or "Woody") == true
        && (charring || d.defName != "Kartonium");

    static bool WoodenBase(ThingDef d) => d.costStuffCount > 0 &&
        d.stuffCategories?.Any(c => c.defName is "WoodLogs" or "Woody") == true;

    static ThingDefCountClass Insert(ThingDef d) =>
        d.costList?.FirstOrDefault(c => Wood(c.thingDef) && c.count >= 4);

    public static (ThingDef def, int count) Material(Thing t, bool charring = false)
    {
        if (WoodenBase(t.def) && Wood(t.Stuff, charring))
            return (t.Stuff, t.def.costStuffCount);
        var part = Insert(t.def);
        return (part?.thingDef, part?.count ?? 0);
    }

    static Recycling()
    {
        foreach (var name in new[] { "HSKWWR_Dismantle", "HSKWWR_Carbonize" })
        {
            var r = DefDatabase<RecipeDef>.GetNamed(name);
            foreach (var d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (d.category != ThingCategory.Item || d.IsStuff || typeof(UnfinishedThing).IsAssignableFrom(d.thingClass) ||
                    d.ingestible != null || (!WoodenBase(d) && Insert(d) == null)) continue;
                r.ingredients[0].filter.SetAllow(d, true);
                r.fixedIngredientFilter.SetAllow(d, true);
                // Keep valuables, apparel and composite products opt-in.
                r.defaultIngredientFilter.SetAllow(d, d.defName is "MeleeWeapon_Club" or "Bow_Short" or
                    "Bow_Recurve" or "Bow_Great" or "Crossbow" or "Arbalest" or "Norbal_Scorpion" or
                    "Shield_Tribal" or "Shield_Kite");
            }
        }
        var harmony = new Harmony("mmortall.hsk.woodenweaponrecycling");
        harmony.Patch(AccessTools.Method(typeof(Bill), nameof(Bill.GetWorkAmount)),
            postfix: new HarmonyMethod(typeof(Recycling), nameof(Work)));
        harmony.Patch(AccessTools.Method(typeof(GenRecipe), nameof(GenRecipe.MakeRecipeProducts)),
            postfix: new HarmonyMethod(typeof(Recycling), nameof(Products)));
    }

    static bool Universal(RecipeDef r) => r?.defName is "HSKWWR_Dismantle" or "HSKWWR_Carbonize";
    static bool Charring(RecipeDef r) => r?.defName == "HSKWWR_Carbonize";
    static int Fuel(Thing t, int count) => t.def.defName switch
    {
        "MeleeWeapon_Club" or "Bow_Short" or "Bow_Recurve" => 3,
        "Bow_Great" or "Crossbow" or "Arbalest" or "Norbal_Scorpion" => 4,
        _ => Math.Clamp(count / 12, 1, 4)
    };

    static void Work(Bill __instance, Thing thing, ref float __result)
    {
        if (!Universal(__instance.recipe) || thing == null || Fuel(thing, Material(thing, Charring(__instance.recipe)).count) < 4) return;
        __result = __instance.recipe.defName == "HSKWWR_Dismantle" ? 180 :
            thing.def.defName == "Shield_Kite" ? 360 : 320;
    }

    static Thing Stack(ThingDef def, int count)
    {
        Thing product = ThingMaker.MakeThing(def);
        product.stackCount = count;
        return product;
    }

    static void Products(RecipeDef recipeDef, List<Thing> ingredients, ref IEnumerable<Thing> __result)
    {
        if (!Universal(recipeDef) || ingredients?.Count != 1) return;
        var item = ingredients[0];
        var material = Material(item, Charring(recipeDef));
        if (material.count < 4) return;
        bool saw = recipeDef.defName == "HSKWWR_Dismantle";
        // Charring returns half the wood cost as charcoal; dismantling returns firewood.
        int fuel = Fuel(item, material.count);
        var output = new List<Thing> { Stack(recipeDef.products[0].thingDef, saw ? fuel : Math.Max(1, material.count / 2)) };
        if (saw)
        {
            int amount = material.count / 4;
            int limit = Math.Max(1, material.def.stackLimit);
            for (; amount > 0; amount -= limit) output.Add(Stack(material.def, Math.Min(amount, limit)));
        }
        if (item.def.costList != null)
            foreach (var part in item.def.costList)
                if (part.count > 1 && part.thingDef.defName is "ComponentMedieval" or "ComponentIndustrial")
                    output.Add(Stack(part.thingDef, 1));
        __result = output;
    }
}
