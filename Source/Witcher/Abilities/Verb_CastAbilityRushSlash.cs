using RimWorld;
using RimWorld.Utility;
using Verse;

namespace WitcherBase
{
    public class Verb_CastAbilityRushSlash : Verb_CastAbilityJump
    {
        public override ThingDef JumpFlyerDef => WitcherDefOf.Witcher_RushFlyer;

        public override void OrderForceTarget(LocalTargetInfo target)
        {
            ability.QueueCastingJob(target, null);
        }

        public override bool ValidateTarget(LocalTargetInfo target, bool showMessages = true)
        {
            Pawn victim = target.Pawn;
            if (caster == null || victim == null)
            {
                return false;
            }

            if (!CanHitTarget(target) || !WitcherRushUtility.LandingCell(CasterPawn, victim).IsValid)
            {
                return false;
            }

            if (!ReloadableUtility.CanUseConsideringQueuedJobs(CasterPawn, EquipmentSource))
            {
                return false;
            }

            for (int i = 0; i < ability.EffectComps.Count; i++)
            {
                if (!ability.EffectComps[i].Valid(target, showMessages))
                {
                    return false;
                }
            }

            return true;
        }

        protected override bool TryCastShot()
        {
            Pawn victim = currentTarget.Pawn;
            Pawn casterPawn = CasterPawn;
            if (victim == null || casterPawn == null)
            {
                return false;
            }

            if (!WitcherRushUtility.LandingCell(casterPawn, victim).IsValid)
            {
                return false;
            }

            if (!ability.Activate(currentTarget, currentDestination))
            {
                return false;
            }

            for (int i = 0; i < ability.EffectComps.Count; i++)
            {
                if (ability.EffectComps[i] is CompAbilityEffect_WitcherJumpSlash slash)
                {
                    slash.BeginCast();
                }
            }

            return WitcherRushUtility.TryRush(casterPawn, victim, ability, verbProps, JumpFlyerDef, ReloadableCompSource);
        }
    }
}
