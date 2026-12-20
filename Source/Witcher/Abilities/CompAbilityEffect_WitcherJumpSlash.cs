using RimWorld;
using Verse;

namespace WitcherBase
{
    public class CompAbilityEffect_WitcherJumpSlash : CompAbilityEffect, ICompAbilityEffectOnJumpCompleted
    {
        public const int MaxChainSlashes = 100;

        public new CompProperties_AbilityWitcherJumpSlash Props => (CompProperties_AbilityWitcherJumpSlash)props;

        private int chainSlashes;

        public void BeginCast()
        {
            chainSlashes = 0;
        }

        public override void CompTick()
        {
            base.CompTick();
            EnsureVerbBound();
        }

        public override void OnGizmoUpdate()
        {
            EnsureVerbBound();
            base.OnGizmoUpdate();
        }

        private void EnsureVerbBound()
        {
            if (parent?.verb is Verb_CastAbility cast && cast.ability == null)
            {
                cast.ability = parent;
            }
        }

        public void OnJumpCompleted(IntVec3 origin, LocalTargetInfo target)
        {
            Pawn caster = parent.pawn;
            Map map = caster?.Map;
            if (map == null || caster.Dead || !caster.Spawned)
            {
                return;
            }

            chainSlashes++;

            Pawn primary = target.Pawn;
            bool killedPrimary = false;
            foreach (Pawn victim in AffectedPawns(caster, map))
            {
                bool killed = ApplySlash(caster, victim);
                if (victim == primary && killed)
                {
                    killedPrimary = true;
                }
            }

            if (!killedPrimary || chainSlashes >= MaxChainSlashes || caster.Dead || caster.Downed || !caster.Spawned || caster.Map == null)
            {
                return;
            }

            Verb verb = parent.verb;
            float range = verb != null ? verb.EffectiveRange : parent.def.verbProperties.range;
            VerbProperties verbProps = verb != null ? verb.verbProps : parent.def.verbProperties;
            Pawn next = WitcherRushUtility.NearestChainTarget(caster, range, caster.Map);
            if (next == null)
            {
                return;
            }

            WitcherRushUtility.TryRush(caster, next, parent, verbProps, WitcherDefOf.Witcher_RushFlyer);
        }

        public override bool Valid(LocalTargetInfo target, bool throwMessages = false)
        {
            if (target.Pawn == null || !target.Pawn.Spawned || target.Pawn.Dead)
            {
                return false;
            }

            if (!target.Pawn.HostileTo(parent.pawn))
            {
                return false;
            }

            return true;
        }

        public override bool AICanTargetNow(LocalTargetInfo target)
        {
            return target.Pawn != null && target.Pawn.HostileTo(parent.pawn);
        }

        public override string ExtraTooltipPart()
        {
            Pawn caster = parent.pawn;
            if (caster == null)
            {
                return null;
            }

            return "Slash damage: " + SlashDamage(caster).ToString("0");
        }

        private System.Collections.Generic.IEnumerable<Pawn> AffectedPawns(Pawn caster, Map map)
        {
            foreach (Thing thing in GenRadial.RadialDistinctThingsAround(caster.Position, map, Props.slashRadius, true))
            {
                if (thing is Pawn pawn
                    && pawn != caster
                    && pawn.Spawned
                    && !pawn.Dead
                    && pawn.HostileTo(caster))
                {
                    yield return pawn;
                }
            }
        }

        private bool ApplySlash(Pawn caster, Pawn victim)
        {
            DamageInfo dinfo = new DamageInfo(
                DamageDefOf.Cut,
                SlashDamage(caster),
                SlashArmorPenetration(caster),
                -1f,
                caster,
                TorsoOrHead(victim));
            victim.TakeDamage(dinfo);

            bool killed = victim.Destroyed || victim.Dead;
            if (killed || !victim.Spawned || Props.stunTicks <= 0)
            {
                return killed;
            }

            if (victim.stances?.stunner != null)
            {
                victim.stances.stunner.StunFor(Props.stunTicks, caster);
            }

            return false;
        }

        private static BodyPartRecord TorsoOrHead(Pawn victim)
        {
            BodyPartRecord torso = null;
            BodyPartRecord head = null;
            foreach (BodyPartRecord part in victim.health.hediffSet.GetNotMissingParts())
            {
                if (part.def == BodyPartDefOf.Torso)
                {
                    torso = part;
                }
                else if (part.def == BodyPartDefOf.Head)
                {
                    head = part;
                }
            }

            if (torso != null && head != null)
            {
                return Rand.Bool ? torso : head;
            }

            return torso ?? head;
        }

        private float SlashDamage(Pawn caster)
        {
            return AbilitySlashDamage(caster) + WeaponSlash(caster, out _);
        }

        private float SlashArmorPenetration(Pawn caster)
        {
            WeaponSlash(caster, out float armorPenetration);
            return armorPenetration;
        }

        private float AbilitySlashDamage(Pawn caster)
        {
            int level = 0;
            SkillRecord skill = caster.skills?.GetSkill(SkillDefOf.Melee);
            if (skill != null && !skill.TotallyDisabled)
            {
                level = skill.Level;
            }

            float skillFactor = 1f + (0.03f * level);
            float meleeFactor = caster.GetStatValue(StatDefOf.MeleeDamageFactor);
            return Props.damageAmount * skillFactor * meleeFactor;
        }

        private float WeaponSlash(Pawn caster, out float armorPenetration)
        {
            armorPenetration = Props.armorPenetration;
            Thing weapon = caster.equipment?.Primary;
            if (weapon?.def?.tools == null)
            {
                return 0f;
            }

            Tool bestTool = null;
            VerbProperties bestProps = null;
            float bestDamage = -1f;
            foreach (Tool candidate in weapon.def.tools)
            {
                if (!IsSharp(candidate))
                {
                    continue;
                }

                VerbProperties props = MeleeVerbProps(candidate);
                if (props == null)
                {
                    continue;
                }

                float damage = props.AdjustedMeleeDamageAmount(candidate, caster, weapon, null);
                if (damage > bestDamage)
                {
                    bestDamage = damage;
                    bestTool = candidate;
                    bestProps = props;
                }
            }

            if (bestTool == null)
            {
                return 0f;
            }

            armorPenetration = bestProps.AdjustedArmorPenetration(bestTool, caster, weapon, null);
            return bestDamage;
        }

        private static bool IsSharp(Tool tool)
        {
            if (tool.capacities == null)
            {
                return false;
            }

            for (int i = 0; i < tool.capacities.Count; i++)
            {
                ToolCapacityDef capacity = tool.capacities[i];
                if (capacity.defName == "Cut" || capacity.defName == "Stab")
                {
                    return true;
                }
            }

            return false;
        }

        private static VerbProperties MeleeVerbProps(Tool tool)
        {
            foreach (VerbProperties props in tool.VerbsProperties)
            {
                if (props.IsMeleeAttack)
                {
                    return props;
                }
            }

            return null;
        }
    }
}
