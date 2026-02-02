using NepalmFire;
using RimWorld;
using System.Collections.Generic;
using UnityEngine;
using Verse;
using Verse.Sound;
using FireFlamework;

namespace NepalmFire
{
    public class NepalmFire : FireFrame
    {
        public const float MinFireSize = 0.1f;

        private const float MinSizeForSpark = 1f;

        private const float TicksBetweenSparksBase = 300f;

        private const float TicksBetweenSparksReductionPerFireSize = 40f;

        private const float MinTicksBetweenSparks = 150f;

        public const float MaxFireSize = 1.75f;

        private const int TicksToBurnFloor = 7500;

        private const int ComplexCalcsInterval = 150;

        private const float MinSizeForIgniteMovables = 0.4f;

        private const float FireBaseGrowthPerTick = 0.00055f;

        private const int SmokeIntervalRandomAddon = 10;

        private const float BaseSkyExtinguishChance = 0.04f;

        private const int BaseSkyExtinguishDamage = 10;

        private const float HeatPerFireSizePerInterval = 160f;

        private const float HeatFactorWhenDoorPresent = 0.15f;

        private const float SnowClearRadiusPerFireSize = 3f;

        private const float SnowClearDepthFactor = 0.1f;

        private const int FireCountParticlesOff = 15;

        public override void TickInterval(int delta)
        {
            ticksSinceSpawn += delta;
            if (lastFireCountUpdateTick != Find.TickManager.TicksGame)
            {
                fireCount = base.Map.listerThings.ThingsOfDef(def).Count;
                lastFireCountUpdateTick = Find.TickManager.TicksGame;
            }
            if ((sustainer == null || sustainer.Ended) && !base.Position.Fogged(base.Map))
            {
                SoundInfo info = SoundInfo.InMap(new TargetInfo(base.Position, base.Map), MaintenanceType.PerTick);
                sustainer = SustainerAggregatorUtility.AggregateOrSpawnSustainerFor(this, SoundDefOf.FireBurning, info);
            }
            using (ProfilerBlock.Scope("Spawn particles"))
            {
                ticksUntilSmoke -= delta;
                if (ticksUntilSmoke <= 0)
                {
                    SpawnSmokeParticles();
                }
                if (fireCount < 15 && fireSize > 0.7f && Rand.Value < fireSize * 0.01f)
                {
                    FF_FleckMaker.ThrowMicroSparks(DrawPos, base.Map, Ext.MicroSparksFleckDef);
                }
            }
            if (this.IsHashIntervalTick(150, delta))
            {
                DoComplexCalcs();
            }
            if (ticksSinceSpawn >= 7500)
            {
                TryBurnFloor();
            }
        }

        private void SpawnSmokeParticles()
        {
            if (fireCount < 15)
            {
                FF_FleckMaker.ThrowSmoke(DrawPos, base.Map, fireSize, Ext.SmokeFleckDef);
            }
            if (fireSize > 0.5f && parent == null)
            {
                FF_FleckMaker.ThrowFireGlow(base.Position.ToVector3Shifted(), base.Map, fireSize, Ext.FireGlowFleckDef);
            }
            float num = fireSize / 2f;
            if (num > 1f)
            {
                num = 1f;
            }
            num = 1f - num;
            ticksUntilSmoke = SmokeIntervalRange.Lerped(num) + (int)(10f * Rand.Value);
        }

        private void DoComplexCalcs()
        {
            bool flag = false;
            flammableList.Clear();
            flammabilityMax = 0f;
            if (!base.Position.GetTerrain(base.Map).extinguishesFire)
            {
                if (parent == null)
                {
                    if (base.Position.TerrainFlammableNow(base.Map))
                    {
                        flammabilityMax = base.Position.TerrainFlammability(base.Map);
                    }
                    List<Thing> list = base.Map.thingGrid.ThingsListAt(base.Position);
                    for (int i = 0; i < list.Count; i++)
                    {
                        Thing thing = list[i];
                        if (thing is Building_Door)
                        {
                            flag = true;
                        }
                        float statValue = thing.GetStatValue(StatDefOf.Flammability);
                        if (!(statValue < 0.01f))
                        {
                            flammableList.Add(list[i]);
                            if (statValue > flammabilityMax)
                            {
                                flammabilityMax = statValue;
                            }
                            if (parent == null && fireSize > 0.4f && list[i].def.category == ThingCategory.Pawn && Rand.Chance(NepalmFireUtility.ChanceToAttachNepalmFireCumulative(list[i], 150f)))
                            {
                                list[i].TryAttachNepalmFire(fireSize * 0.2f, instigator);
                            }
                        }
                    }
                }
                else
                {
                    flammableList.Add(parent);
                    flammabilityMax = parent.GetStatValue(StatDefOf.Flammability);
                }
            }
            if (flammabilityMax < 0.01f)
            {
                Destroy();
                return;
            }
            Thing thing2 = ((parent != null) ? parent : ((flammableList.Count <= 0) ? null : flammableList.RandomElement()));
            if (thing2 != null && (!(fireSize < 0.4f) || thing2 == parent || thing2.def.category != ThingCategory.Pawn))
            {
                DoFireDamage(thing2);
            }
            if (base.Spawned)
            {
                float num = fireSize * 160f;
                if (flag)
                {
                    num *= 0.15f;
                }
                GenTemperature.PushHeat(base.Position, base.Map, num);
                if (Rand.Value < 0.4f)
                {
                    float radius = fireSize * 3f;
                    WeatherBuildupUtility.AddSnowRadial(base.Position, base.Map, radius, 0f - fireSize * 0.1f);
                }
                float effectiveVacuumForFire = FireUtility.GetEffectiveVacuumForFire(base.Position, base.Map);
                fireSize += 0.00055f * flammabilityMax * 150f * (1f - effectiveVacuumForFire); ;
                if (fireSize > 1.75f)
                {
                    fireSize = 1.75f;
                }
                if (effectiveVacuumForFire > 0f)
                {
                    TakeDamage(new DamageInfo(Ext.extinguishDamageDef, 20f * effectiveVacuumForFire));
                }
            }
        }

        private void TryBurnFloor()
        {
            if (parent == null && base.Spawned && base.Position.TerrainFlammableNow(base.Map))
            {
                base.Map.terrainGrid.Notify_TerrainBurned(base.Position);
            }
        }

        private void DoFireDamage(Thing targ)
        {
            int num = GenMath.RoundRandom(Mathf.Clamp(0.0125f + 0.0036f * fireSize, 0.0125f, 0.05f) * 150f);
            if (num < 1)
            {
                num = 1;
            }
            if (targ is Pawn pawn)
            {
                BattleLogEntry_DamageTaken battleLogEntry_DamageTaken = new BattleLogEntry_DamageTaken(pawn, RulePackDefOf.DamageEvent_Fire);
                Find.BattleLog.Add(battleLogEntry_DamageTaken);
                DamageInfo dinfo = new DamageInfo(CF_DefOf.NepalmFlame, num, 0, -1f, instigator ?? this);
                dinfo.SetBodyRegion(BodyPartHeight.Undefined, BodyPartDepth.Outside);
                targ.TakeDamage(dinfo).AssociateWithLog(battleLogEntry_DamageTaken);
                if (pawn.apparel != null && pawn.apparel.WornApparel.TryRandomElement(out var result))
                {
                    result.TakeDamage(new DamageInfo(CF_DefOf.NepalmFlame, num, 0, -1f, instigator ?? this));
                }
            }
            else
            {
                targ.TakeDamage(new DamageInfo(CF_DefOf.NepalmFlame, num, 0, -1f, instigator ?? this));
            }
        }
    }
}
