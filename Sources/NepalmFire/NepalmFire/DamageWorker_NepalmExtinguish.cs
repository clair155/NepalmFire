using NepalmFire;
using Verse;
using FireFlamework;

namespace NepalmFire
{
    public class DamageWorker_NepalmExtinguish : DamageWorker
    {
        private const float DamageAmountToFireSizeRatio = 0.01f;

        public override DamageResult Apply(DamageInfo dinfo, Thing victim)
        {
            DamageResult result = new DamageResult();
            NepalmFire fire = victim as NepalmFire;
            if (fire == null || fire.Destroyed)
            {
                Thing thing = victim?.GetAttachment(CF_DefOf.NepalmFire);
                if (thing != null)
                {
                    fire = (NepalmFire)thing;
                }
            }
            if (fire != null && !fire.Destroyed)
            {
                base.Apply(dinfo, victim);
                fire.fireSize -= dinfo.Amount * 0.01f;
                if (fire.fireSize < 0.1f)
                {
                    fire.Destroy();
                }
            }
            if (victim is Pawn pawn)
            {
                Hediff hediff = HediffMaker.MakeHediff(dinfo.Def.hediff, pawn);
                hediff.Severity = dinfo.Amount;
                pawn.health.AddHediff(hediff, null, dinfo);
            }
            return result;
        }
    }
}
