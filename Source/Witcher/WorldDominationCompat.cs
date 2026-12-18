using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace WitcherBase
{
    public static class WorldDominationCompat
    {
        private const string HarmonyId = "witcher.base.worlddomination";

        private static Func<Pawn, bool> isContendingPlayerFighter;

        public static void Apply()
        {
            try
            {
                Type utility = AccessTools.TypeByName("TSA_WorldDomination.WD_TempEncounterAerialLeaveUtility");
                if (utility == null)
                {
                    return;
                }

                MethodInfo standing = AccessTools.Method(utility, "AnyPlayerForceStandingOnMap");
                MethodInfo contending = AccessTools.Method(utility, "IsContendingPlayerFighter");
                if (standing == null || contending == null)
                {
                    Log.Warning("[Witcher] World Domination clash check was not found. A flying witcher can still end a caravan clash.");
                    return;
                }

                isContendingPlayerFighter = (Func<Pawn, bool>)Delegate.CreateDelegate(typeof(Func<Pawn, bool>), contending);
                Harmony harmony = new Harmony(HarmonyId);
                harmony.Patch(standing, postfix: new HarmonyMethod(typeof(WorldDominationCompat), nameof(CountFlyerPawns)));
            }
            catch (Exception ex)
            {
                Log.Warning("[Witcher] Could not patch World Domination caravan clash: " + ex);
            }
        }

        public static void CountFlyerPawns(Map map, ref bool __result)
        {
            if (__result || map == null || isContendingPlayerFighter == null)
            {
                return;
            }

            if (FlyerHoldsFighter(map, ThingDefOf.PawnFlyer) || FlyerHoldsFighter(map, WitcherDefOf.Witcher_RushFlyer))
            {
                __result = true;
            }
        }

        private static bool FlyerHoldsFighter(Map map, ThingDef def)
        {
            if (def == null)
            {
                return false;
            }

            List<Thing> things = map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < things.Count; i++)
            {
                if (things[i] is PawnFlyer flyer && flyer.FlyingPawn != null && isContendingPlayerFighter(flyer.FlyingPawn))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
