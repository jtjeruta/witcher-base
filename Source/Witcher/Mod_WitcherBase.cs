using RimWorld;
using Verse;

namespace WitcherBase
{
    public class Mod_WitcherBase : Mod
    {
        public Mod_WitcherBase(ModContentPack content) : base(content)
        {
            if (ModsConfig.IsActive("brrainz.harmony") && ModsConfig.IsActive("TSA.WorldDominationExperimental"))
            {
                WorldDominationCompat.Apply();
            }
        }
    }
}
