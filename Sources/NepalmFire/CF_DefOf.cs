using RimWorld;
using Verse;

namespace NepalmFire
{
    [DefOf]
    public static class CF_DefOf
    {
        public static ThingDef NepalmFire;

        public static ThingDef NepalmExplosion;

        public static DamageDef NepalmFlame;

        public static DamageDef NepalmExtinguish;


        static CF_DefOf()
        {
            DefOfHelper.EnsureInitializedInCtor(typeof(CF_DefOf));
        }
    }
}
