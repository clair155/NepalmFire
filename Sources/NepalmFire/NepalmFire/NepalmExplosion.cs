using System;
using System.Linq;
using UnityEngine;
using Verse;
using FireFlamework;

namespace NepalmFire
{
    public class NepalmExplosion : Explosion
    {
        public override void Tick()
        {
            int ticksGame = Find.TickManager.TicksGame;
            int num = cellsToAffect.Count - 1;
            while (num >= 0 && ticksGame >= GetCellAffectTick(cellsToAffect[num]))
            {
                try
                {
                    AffectCellNepalm(cellsToAffect[num]);
                }
                catch (Exception ex)
                {
                    Log.Error("Explosion could not affect cell " + cellsToAffect[num].ToString() + ": " + ex);
                }
                cellsToAffect.RemoveAt(num);
                num--;
            }
            if (!cellsToAffect.Any())
            {
                ExplosionEnded();
                Destroy();
            }
        }

        private void AffectCellNepalm(IntVec3 c)
        {
            if (!c.InBounds(base.Map) || (excludeRadius > 0f && (float)c.DistanceToSquared(base.Position) < excludeRadius * excludeRadius))
            {
                return;
            }
            TerrainDef terrain = c.GetTerrain(base.Map);
            bool flag = ShouldCellBeAffectedOnlyByDamage(c);
            if (!flag && Rand.Chance(preExplosionSpawnChance) && c.Walkable(base.Map))
            {
                TrySpawnExplosionThing(preExplosionSpawnThingDef, c, preExplosionSpawnThingCount);
            }
            damType.Worker.ExplosionAffectCell(this, c, damagedThings, ignoredThings, !flag);
            if (!flag)
            {
                if (Rand.Chance(postExplosionSpawnChance) && c.Walkable(base.Map))
                {
                    ThingDef thingDef = (terrain.IsWater ? (postExplosionSpawnThingDefWater ?? postExplosionSpawnThingDef) : postExplosionSpawnThingDef);
                    TrySpawnExplosionThing(thingDef, c, postExplosionSpawnThingCount);
                }
                if (postExplosionGasType.HasValue)
                {
                    float num = postExplosionGasRadiusOverride ?? radius;
                    float num2 = num * num;
                    if ((float)c.DistanceToSquared(base.Position) <= num2)
                    {
                        GasUtility.AddGas(c, base.Map, postExplosionGasType.Value, postExplosionGasAmount);
                    }
                }
            }
            float num3 = chanceToStartFire;
            if (damageFalloff)
            {
                num3 *= Mathf.Lerp(1f, 0.2f, c.DistanceTo(base.Position) / radius);
            }
            if (Rand.Chance(num3))
            {
                NepalmFireUtility.TryStartNepalmFireIn(c, base.Map, Rand.Range(0.1f, 0.925f), instigator, flammabilityChanceCurve);
            }
            if (terrain.temporary)
            {
                TempTerrainProps tempTerrain = terrain.tempTerrain;
                if (tempTerrain != null && tempTerrain.removedByExplosions)
                {
                    base.Map.terrainGrid.RemoveTempTerrain(c);
                }
            }
        }
    }
}
