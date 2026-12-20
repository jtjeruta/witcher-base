using RimWorld;
using Verse;

namespace WitcherBase
{
    [DefOf]
    public static class WitcherDefOf
    {
        // Trial fever hediffs (this mod).
        public static HediffDef Witcher_GrassesFever;
        public static HediffDef Witcher_DreamsFever;
        public static HediffDef Witcher_MutagensFever;

        // Witcher xenotypes (linear progression ladder).
        public static XenotypeDef WitcherInitiate;
        public static XenotypeDef Witcher;
        public static XenotypeDef WitcherMaster;
        public static XenotypeDef WitcherMutated;

        // Neutral backstories applied on trial survival (no work disables).
        public static BackstoryDef WitcherTrialChildhood;
        public static BackstoryDef WitcherTrialAdulthood;

        // Custom genes.
        public static GeneDef Witcher_ContractGene;
        public static GeneDef Witcher_Metabolism_I;
        public static GeneDef Witcher_Metabolism_II;
        public static GeneDef Witcher_Metabolism_III;
        public static GeneDef Witcher_Metabolism_IV;
        public static GeneDef Witcher_HardyRest;
        public static GeneDef Witcher_DulledBonds;

        // Ground rush used by the slash chain.
        public static ThingDef Witcher_RushFlyer;

        // Research and quest defs.
        public static ResearchProjectDef Witcher_Traditions;
        public static ResearchProjectDef Witcher_TrialOfGrasses;
        public static ResearchProjectDef Witcher_TrialOfMountains;
        public static QuestScriptDef Witcher_TrialOfMountainsQuest;

        static WitcherDefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(WitcherDefOf));
        }
    }
}
