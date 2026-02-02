using System.Collections.Generic;
using NepalmFire;
using RimWorld;
using Verse;
using FireFlamework;

namespace NepalmFire
{
    public class DamageWorker_NepalmFlame : DamageWorker_AddInjury
    {
        public override DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            Pawn pawn = victim as Pawn;
            if (pawn != null && pawn.Faction == Faction.OfPlayer)
            {
                Find.TickManager.slower.SignalForceNormalSpeedShort();
            }
            Map map = victim.Map;
            DamageResult damageResult = base.Apply(dinfo, victim);
            if (map == null)
            {
                return damageResult;
            }
            if (!damageResult.deflected && !dinfo.InstantPermanentInjury && Rand.Chance(NepalmFireUtility.ChanceToAttachNepalmFireFromEvent(victim)))
            {
                victim.TryAttachNepalmFire(Rand.Range(0.15f, 0.25f), dinfo.Instigator);
            }
            if (victim.Destroyed && pawn == null)
            {
                foreach (IntVec3 item in victim.OccupiedRect())
                {
                    FilthMaker.TryMakeFilth(item, map, ThingDefOf.Filth_Ash);
                }
            }
            return damageResult;
        }

        public override void ExplosionAffectCell(Explosion explosion, IntVec3 c, List<Thing> damagedThings, List<Thing> ignoredThings, bool canThrowMotes)
        {
            base.ExplosionAffectCell(explosion, c, damagedThings, ignoredThings, canThrowMotes);
            if (def == CF_DefOf.NepalmFlame && Rand.Chance(NepalmFireUtility.ChanceToStartNepalmFireIn(c, explosion.Map)))
            {
                NepalmFireUtility.TryStartNepalmFireIn(c, explosion.Map, Rand.Range(0.2f, 0.6f), explosion.instigator);
            }
        }
    }
}
