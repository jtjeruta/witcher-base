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

        private static readonly string[] OutpostTeardownMethods =
        {
            "ResolveManualVictory",
            "ResolveManualDefeat",
            "ResolveRaidLaunchFailed",
            "AbortEncounterRestoreDefenders",
            "EvacuateSurvivorsAsCaravanForOwnerDestroy"
        };

        private static Func<Pawn, bool> isContendingPlayerFighter;

        public static void Apply()
        {
            try
            {
                Harmony harmony = new Harmony(HarmonyId);
                PatchClashStandingCheck(harmony);
                PatchOutpostDefenseTeardown(harmony);
            }
            catch (Exception ex)
            {
                Log.Warning("[Witcher] Could not patch World Domination encounter teardown: " + ex);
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

        public static void LandFlyersBeforeTeardown(MapComponent __instance)
        {
            Map map = __instance?.map;
            if (map == null)
            {
                return;
            }

            LandPlayerFlyers(map, ThingDefOf.PawnFlyer);
            LandPlayerFlyers(map, WitcherDefOf.Witcher_RushFlyer);
        }

        private static void PatchClashStandingCheck(Harmony harmony)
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
            harmony.Patch(standing, postfix: new HarmonyMethod(typeof(WorldDominationCompat), nameof(CountFlyerPawns)));
        }

        private static void PatchOutpostDefenseTeardown(Harmony harmony)
        {
            Type defense = AccessTools.TypeByName("TSA_WorldDomination.WD_MapComponent_OutpostDefense");
            if (defense == null)
            {
                Log.Warning("[Witcher] World Domination outpost defense was not found. A flying witcher can still be lost when that map is removed.");
                return;
            }

            HarmonyMethod prefix = new HarmonyMethod(typeof(WorldDominationCompat), nameof(LandFlyersBeforeTeardown));
            for (int i = 0; i < OutpostTeardownMethods.Length; i++)
            {
                MethodInfo method = AccessTools.Method(defense, OutpostTeardownMethods[i]);
                if (method == null)
                {
                    Log.Warning("[Witcher] World Domination outpost defense method " + OutpostTeardownMethods[i] + " was not found. A flying witcher can still be lost when that map is removed.");
                    continue;
                }

                harmony.Patch(method, prefix: prefix);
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

        private static void LandPlayerFlyers(Map map, ThingDef def)
        {
            if (def == null || map.listerThings == null)
            {
                return;
            }

            List<Thing> things = map.listerThings.ThingsOfDef(def);
            if (things == null || things.Count == 0)
            {
                return;
            }

            List<PawnFlyer> flyers = new List<PawnFlyer>();
            for (int i = 0; i < things.Count; i++)
            {
                if (things[i] is PawnFlyer flyer)
                {
                    flyers.Add(flyer);
                }
            }

            for (int i = 0; i < flyers.Count; i++)
            {
                LandPlayerFlyer(map, flyers[i]);
            }
        }

        private static void LandPlayerFlyer(Map map, PawnFlyer flyer)
        {
            if (flyer == null || flyer.Destroyed)
            {
                return;
            }

            Pawn pawn = flyer.FlyingPawn;
            if (pawn == null || pawn.Destroyed || pawn.Dead || pawn.Faction == null || !pawn.Faction.IsPlayer)
            {
                return;
            }

            ThingOwner contents = flyer.GetDirectlyHeldThings();
            if (contents == null)
            {
                return;
            }

            IntVec3 cell = flyer.Position;
            if (!cell.IsValid || !cell.InBounds(map))
            {
                cell = map.Center;
            }

            contents.TryDrop(pawn, cell, map, ThingPlaceMode.Near, out _, playDropSound: false);
            DropLeftoverContents(contents, cell, map);

            if (!pawn.Spawned)
            {
                Log.Warning("[Witcher] Could not land a flying player pawn before World Domination removed the outpost defense map.");
                return;
            }

            if (!flyer.Destroyed)
            {
                flyer.Destroy();
            }
        }

        private static void DropLeftoverContents(ThingOwner contents, IntVec3 cell, Map map)
        {
            for (int i = contents.Count - 1; i >= 0; i--)
            {
                Thing leftover = contents[i];
                if (leftover != null && !leftover.Destroyed)
                {
                    contents.TryDrop(leftover, cell, map, ThingPlaceMode.Near, out _, playDropSound: false);
                }
            }
        }
    }
}
