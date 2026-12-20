using System.Collections.Generic;
using RimWorld;
using Verse;

namespace WitcherBase
{
    // Removes stale Witcher_ContractGene from pawns promoted past the Witcher stage.
    // Also grants the matching metabolism-offset gene to witchers already in a save.
    public class GameComponent_WitcherContractCleanup : GameComponent
    {
        private const int CleanupIntervalTicks = 250;

        private int ticksUntilCleanup;

        public GameComponent_WitcherContractCleanup(Game game)
        {
        }

        public override void FinalizeInit()
        {
            base.FinalizeInit();
            RunCleanup();
            GrantMetabolismGenes();
        }

        public override void GameComponentTick()
        {
            base.GameComponentTick();

            if (--ticksUntilCleanup > 0)
            {
                return;
            }

            ticksUntilCleanup = CleanupIntervalTicks;
            RunCleanup();
        }

        private static void RunCleanup()
        {
            if (WitcherDefOf.Witcher_ContractGene == null)
            {
                return;
            }

            foreach (Map map in Find.Maps)
            {
                if (map == null)
                {
                    continue;
                }

                foreach (Pawn pawn in map.mapPawns.AllPawnsSpawned)
                {
                    TryStripStaleContractGene(pawn);
                }
            }
        }

        private static void TryStripStaleContractGene(Pawn pawn)
        {
            if (pawn?.genes == null || pawn.Dead)
            {
                return;
            }

            XenotypeDef xenotype = pawn.genes.Xenotype;
            if (xenotype != WitcherDefOf.WitcherMaster && xenotype != WitcherDefOf.WitcherMutated)
            {
                return;
            }

            Gene contractGene = pawn.genes.GetGene(WitcherDefOf.Witcher_ContractGene);
            if (contractGene == null)
            {
                return;
            }

            pawn.genes.RemoveGene(contractGene);
        }

        private static void GrantMetabolismGenes()
        {
            if (WitcherDefOf.Witcher_Metabolism_I == null
                || WitcherDefOf.Witcher_Metabolism_II == null
                || WitcherDefOf.Witcher_Metabolism_III == null
                || WitcherDefOf.Witcher_Metabolism_IV == null)
            {
                return;
            }

            List<Pawn> pawns = PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead;
            for (int i = 0; i < pawns.Count; i++)
            {
                TryGrantMetabolismGene(pawns[i]);
            }
        }

        private static void TryGrantMetabolismGene(Pawn pawn)
        {
            if (pawn?.genes == null)
            {
                return;
            }

            StripLeftoverComplexityGenes(pawn);

            GeneDef wanted = MetabolismGeneFor(pawn.genes.Xenotype);
            if (wanted == null)
            {
                StripOtherMetabolismGenes(pawn, null);
                return;
            }

            StripOtherMetabolismGenes(pawn, wanted);

            if (pawn.genes.GetGene(wanted) == null)
            {
                pawn.genes.AddGene(wanted, xenogene: true);
            }
        }

        private static GeneDef MetabolismGeneFor(XenotypeDef xenotype)
        {
            if (xenotype == WitcherDefOf.WitcherInitiate)
            {
                return WitcherDefOf.Witcher_Metabolism_I;
            }

            if (xenotype == WitcherDefOf.Witcher)
            {
                return WitcherDefOf.Witcher_Metabolism_II;
            }

            if (xenotype == WitcherDefOf.WitcherMaster)
            {
                return WitcherDefOf.Witcher_Metabolism_III;
            }

            if (xenotype == WitcherDefOf.WitcherMutated)
            {
                return WitcherDefOf.Witcher_Metabolism_IV;
            }

            return null;
        }

        private static void StripLeftoverComplexityGenes(Pawn pawn)
        {
            List<Gene> genes = pawn.genes.GenesListForReading;
            for (int i = genes.Count - 1; i >= 0; i--)
            {
                Gene gene = genes[i];
                string defName = gene?.def?.defName;
                if (defName == "Witcher_Complexity_I"
                    || defName == "Witcher_Complexity_II"
                    || defName == "Witcher_Complexity_III"
                    || defName == "Witcher_Complexity_IV")
                {
                    pawn.genes.RemoveGene(gene);
                }
            }
        }

        private static void StripOtherMetabolismGenes(Pawn pawn, GeneDef keep)
        {
            StripMetabolismGene(pawn, WitcherDefOf.Witcher_Metabolism_I, keep);
            StripMetabolismGene(pawn, WitcherDefOf.Witcher_Metabolism_II, keep);
            StripMetabolismGene(pawn, WitcherDefOf.Witcher_Metabolism_III, keep);
            StripMetabolismGene(pawn, WitcherDefOf.Witcher_Metabolism_IV, keep);
        }

        private static void StripMetabolismGene(Pawn pawn, GeneDef geneDef, GeneDef keep)
        {
            if (geneDef == null || geneDef == keep)
            {
                return;
            }

            Gene gene = pawn.genes.GetGene(geneDef);
            if (gene != null)
            {
                pawn.genes.RemoveGene(gene);
            }
        }
    }
}
