using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using FireFlamework;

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
