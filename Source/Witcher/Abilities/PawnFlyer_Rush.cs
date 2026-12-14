using RimWorld;
using UnityEngine;
using Verse;

namespace WitcherBase
{
    public class PawnFlyer_Rush : PawnFlyer
    {
        protected override void TickInterval(int delta)
        {
            FaceTravelDirection();
            base.TickInterval(delta);
        }

        public override void DynamicDrawPhaseAt(DrawPhase phase, Vector3 drawLoc, bool flip = false)
        {
            FaceTravelDirection();
            base.DynamicDrawPhaseAt(phase, drawLoc, flip);
        }

        private void FaceTravelDirection()
        {
            Pawn pawn = FlyingPawn;
            if (pawn == null || pawn.Destroyed)
            {
                return;
            }

            Vector3 travel = DestinationPos - startVec;
            if (travel.sqrMagnitude < 0.01f)
            {
                return;
            }

            Rot4 facing = Rot4.FromAngleFlat(travel.AngleFlat());
            pawn.Rotation = facing;
            Rotation = facing;
        }
    }
}
