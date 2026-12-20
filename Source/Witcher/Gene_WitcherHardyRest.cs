using RimWorld;
using Verse;

namespace WitcherBase
{
    // Keeps Comfort from falling into the uncomfortable band, so rough furniture
    // does not punish a witcher. A real bed can still raise Comfort above that floor.
    public class Gene_WitcherHardyRest : Gene
    {
        private const float ComfortFloor = 0.1f;

        public override void TickInterval(int delta)
        {
            base.TickInterval(delta);

            if (!Active || pawn?.needs == null)
            {
                return;
            }

            Need_Comfort comfort = pawn.needs.TryGetNeed<Need_Comfort>();
            if (comfort != null && comfort.CurLevel < ComfortFloor)
            {
                comfort.CurLevel = ComfortFloor;
            }
        }
    }
}
