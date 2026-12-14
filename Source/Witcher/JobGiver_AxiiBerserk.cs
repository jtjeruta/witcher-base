using RimWorld;
using Verse;
using Verse.AI;

namespace WitcherBase
{
    public class JobGiver_AxiiBerserk : JobGiver_Berserk
    {
        protected override bool IsGoodTarget(Thing thing)
        {
            if (!base.IsGoodTarget(thing))
            {
                return false;
            }

            if (thing.Faction == Faction.OfPlayer)
            {
                return false;
            }

            return thing.HostileTo(Faction.OfPlayer);
        }
    }
}
