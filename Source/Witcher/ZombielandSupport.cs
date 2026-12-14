using RimWorld;
using Verse;

public static class ZombielandSupport
{
    public static bool? CanBecomeZombie(Pawn pawn)
    {
        if (pawn?.genes == null)
        {
            return null;
        }

        GeneDef immunity = DefDatabase<GeneDef>.GetNamedSilentFail("Witcher_Immunity");
        if (immunity != null && pawn.genes.HasActiveGene(immunity))
        {
            return false;
        }

        return null;
    }
}
