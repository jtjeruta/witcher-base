using RimWorld;
using Verse;

namespace WitcherBase
{
    public static class WitcherRushUtility
    {
        public static IntVec3 LandingCell(Pawn caster, Pawn victim)
        {
            Map map = caster?.Map;
            if (map == null || victim == null || !victim.Spawned)
            {
                return IntVec3.Invalid;
            }

            IntVec3 best = IntVec3.Invalid;
            int bestDist = int.MaxValue;
            foreach (IntVec3 cell in GenAdj.CellsAdjacent8Way(victim))
            {
                if (!JumpUtility.ValidJumpTarget(caster, map, cell))
                {
                    continue;
                }

                int dist = cell.DistanceToSquared(caster.Position);
                if (dist < bestDist)
                {
                    bestDist = dist;
                    best = cell;
                }
            }

            if (best.IsValid)
            {
                return best;
            }

            if (JumpUtility.ValidJumpTarget(caster, map, victim.Position))
            {
                return victim.Position;
            }

            return IntVec3.Invalid;
        }

        public static Pawn NearestChainTarget(Pawn caster, float range, Map map)
        {
            Pawn nearest = null;
            int nearestDist = int.MaxValue;
            float rangeSq = range * range;
            foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned)
            {
                if (pawn == caster || pawn.Dead || !pawn.HostileTo(caster))
                {
                    continue;
                }

                int dist = caster.Position.DistanceToSquared(pawn.Position);
                if (dist >= nearestDist || (float)dist > rangeSq)
                {
                    continue;
                }

                if (!GenSight.LineOfSight(caster.Position, pawn.Position, map))
                {
                    continue;
                }

                if (!LandingCell(caster, pawn).IsValid)
                {
                    continue;
                }

                nearest = pawn;
                nearestDist = dist;
            }

            return nearest;
        }

        public static bool TryRush(Pawn caster, Pawn victim, Ability ability, VerbProperties verbProps, ThingDef flyerDef, CompApparelReloadable reloadable = null)
        {
            if (caster == null || victim == null || ability == null || verbProps == null || flyerDef == null)
            {
                return false;
            }

            if (!caster.Spawned || caster.Dead || caster.Downed || caster.Map == null)
            {
                return false;
            }

            if (!victim.Spawned || victim.Dead)
            {
                return false;
            }

            IntVec3 land = LandingCell(caster, victim);
            if (!land.IsValid)
            {
                return false;
            }

            IntVec3 faceCell = land != caster.Position ? land : victim.Position;
            caster.rotationTracker.FaceCell(faceCell);

            return JumpUtility.DoJump(caster, land, reloadable, verbProps, ability, victim, flyerDef);
        }
    }
}
