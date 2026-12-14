using Verse;

namespace WitcherBase
{
    public class PawnFlyerWorker_Rush : PawnFlyerWorker
    {
        public PawnFlyerWorker_Rush(PawnFlyerProperties properties)
            : base(properties)
        {
        }

        public override float GetHeight(float t)
        {
            return 0f;
        }
    }
}
