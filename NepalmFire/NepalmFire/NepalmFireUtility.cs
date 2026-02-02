using System.Collections.Generic;
using NepalmFire;
using RimWorld;
using UnityEngine;
using Verse;
using FireFlamework;

namespace NepalmFire
{
    public static class NepalmFireUtility
    {
        private static readonly SimpleCurve ChanceToCatchNepalmFirePerSecondForPawnFromFlammability = new SimpleCurve
        {
            new CurvePoint(0f, 0f),
            new CurvePoint(0.1f, 0.07f),
            new CurvePoint(0.3f, 1f),
            new CurvePoint(1f, 1f)
        };

        private static readonly List<NepalmFire> fireList = new List<NepalmFire>();

        public static bool CanEverAttachNepalmFire(this Thing t)
        {
            if (t.Destroyed)
            {
                return false;
            }

            //if (!t.FlammableNow)
            //{
            //    return false;
            //}

            if (t.def.category != ThingCategory.Pawn)
            {
                return false;
            }

            if (t.TryGetComp<CompAttachBase>() == null)
            {
                return false;
            }

            return true;
        }

        public static float ChanceToStartNepalmFireIn(IntVec3 c, Map map, SimpleCurve flammabilityChanceCurve = null)
        {
            List<Thing> thingList = c.GetThingList(map);
            float num = c.TerrainFlammability(map);
            for (int i = 0; i < thingList.Count; i++)
            {
                Thing thing = thingList[i];
                if (thing.IsAnyFires())
                {
                    return 0f;
                }

                if (thing.def.category != ThingCategory.Pawn && thingList[i].FlammableNow)
                {
                    num = Mathf.Max(num, thing.GetStatValue(StatDefOf.Flammability));
                }
            }

            if (flammabilityChanceCurve != null)
            {
                num = flammabilityChanceCurve.Evaluate(num);
            }

            if (num > 0f)
            {
                Building edifice = c.GetEdifice(map);
                if (edifice != null && edifice.def.passability == Traversability.Impassable && edifice.OccupiedRect().ContractedBy(1).Contains(c))
                {
                    return 0f;
                }

                List<Thing> thingList2 = c.GetThingList(map);
                for (int j = 0; j < thingList2.Count; j++)
                {
                    if (thingList2[j].def.category == ThingCategory.Filth && !thingList2[j].def.filth.allowsFire)
                    {
                        return 0f;
                    }
                }
            }
            return num;
        }

        public static bool TryStartNepalmFireIn(IntVec3 c, Map map, float fireSize, Thing instigator, SimpleCurve flammabilityChanceCurve = null)
        {
            if (ChanceToStartNepalmFireIn(c, map, flammabilityChanceCurve) <= 0f)
            {
                return false;
            }

            NepalmFire obj = (NepalmFire)ThingMaker.MakeThing(CF_DefOf.NepalmFire);
            obj.fireSize = fireSize;
            obj.instigator = instigator;
            GenSpawn.Spawn(obj, c, map, Rot4.North);
            return true;
        }

        public static float ChanceToAttachNepalmFireFromEvent(Thing t)
        {
            return ChanceToAttachNepalmFireCumulative(t, 60f);
        }

        public static float ChanceToAttachNepalmFireCumulative(Thing t, float freqInTicks)
        {
            if (!t.CanEverAttachNepalmFire())
            {
                return 0f;
            }

            if (t.HasAnyFires(out _))
            {
                return 0f;
            }

            float num = ChanceToCatchNepalmFirePerSecondForPawnFromFlammability.Evaluate(t.GetStatValue(StatDefOf.Flammability));
            return 1f - Mathf.Pow(1f - num, freqInTicks / 60f);
        }

        public static void TryAttachNepalmFire(this Thing t, float fireSize, Thing instigator)
        {
            if (t.CanEverAttachNepalmFire() && !t.HasAnyFires(out _))
            {
                NepalmFire obj = (NepalmFire)ThingMaker.MakeThing(CF_DefOf.NepalmFire);
                obj.fireSize = fireSize;
                obj.instigator = instigator;
                obj.AttachTo(t);
                GenSpawn.Spawn(obj, t.Position, t.Map, Rot4.North);
                Pawn pawn = t as Pawn;
                if (pawn != null)
                {
                    pawn.jobs.StopAll();
                    pawn.records.Increment(RecordDefOf.TimesOnFire);
                }
            }
        }

        //public static bool IsNepalmBurning(this TargetInfo t)
        //{
        //    if (t.HasThing)
        //    {
        //        return t.Thing.IsNepalmBurning();
        //    }

        //    return t.Cell.ContainsStaticNepalmFire(t.Map);
        //}

        //public static bool IsNepalmBurning(this Thing t)
        //{
        //    if (t.Destroyed || !t.Spawned)
        //    {
        //        return false;
        //    }

        //    if (t.def.size == IntVec2.One)
        //    {
        //        if (t is Pawn)
        //        {
        //            return t.HasAttachment(CF_DefOf.NepalmFire);
        //        }

        //        return t.Position.ContainsStaticNepalmFire(t.Map);
        //    }

        //    foreach (IntVec3 item in t.OccupiedRect())
        //    {
        //        if (item.ContainsStaticNepalmFire(t.Map))
        //        {
        //            return true;
        //        }
        //    }

        //    return false;
        //}

        //public static bool ContainsStaticNepalmFire(this IntVec3 c, Map map)
        //{
        //    List<Thing> list = map.thingGrid.ThingsListAt(c);
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        if (list[i] is NepalmFire fire3 && fire3.parent == null)
        //        {
        //            return true;
        //        }
        //    }
        //    return false;
        //}

        //public static int NumNepalmFiresAt(IntVec3 c, Map map)
        //{
        //    List<Thing> list = map.thingGrid.ThingsListAt(c);
        //    int num = 0;
        //    for (int i = 0; i < list.Count; i++)
        //    {
        //        if (list[i].IsNepalmBurning())
        //        {
        //            num++;
        //        }
        //        //if (list[i].def.CompDefForAssignableFrom<CompFireOverlayBase>() != null && (list[i].TryGetComp<CompGlower>()?.Glows ?? false))
        //        //{
        //        //    num++;
        //        //}
        //    }

        //    return num;
        //}

        //public static bool ContainsTrap(this IntVec3 c, Map map)
        //{
        //    Building edifice = c.GetEdifice(map);
        //    if (edifice != null)
        //    {
        //        return edifice is Building_Trap;
        //    }

        //    return false;
        //}

        //public static bool Flammable(this TerrainDef terrain)
        //{
        //    return terrain.GetStatValueAbstract(StatDefOf.Flammability) > 0.01f;
        //}

        //public static bool TerrainFlammableNow(this IntVec3 c, Map map)
        //{
        //    if (!c.GetTerrain(map).Flammable())
        //    {
        //        return false;
        //    }

        //    List<Thing> thingList = c.GetThingList(map);
        //    for (int i = 0; i < thingList.Count; i++)
        //    {
        //        if (thingList[i].FireBulwark)
        //        {
        //            return false;
        //        }
        //    }

        //    return true;
        //}

        //public static List<NepalmFire> GetNepalmFiresNearCell(this IntVec3 cell, Map map)
        //{
        //    fireList.Clear();
        //    Room room = RegionAndRoomQuery.RoomAt(cell, map);
        //    if (room == null || room.Dereferenced || room.Fogged || room.IsHuge || room.TouchesMapEdge)
        //    {
        //        Region region = cell.GetRegion(map);
        //        if (region == null)
        //        {
        //            List<Thing> list = map.thingGrid.ThingsListAt(cell);
        //            for (int i = 0; i < list.Count; i++)
        //            {
        //                NepalmFire fire;
        //                if ((fire = list[i] as NepalmFire) != null && fire.parent == null)
        //                {
        //                    fireList.Add(fire);
        //                }
        //            }
        //        }
        //        else
        //        {
        //            region.ListerThings.GetThingsOfType(fireList);
        //        }
        //    }
        //    else
        //    {
        //        List<Thing> containedAndAdjacentThings = room.ContainedAndAdjacentThings;
        //        for (int j = 0; j < containedAndAdjacentThings.Count; j++)
        //        {
        //            NepalmFire item;
        //            if ((item = containedAndAdjacentThings[j] as NepalmFire) != null)
        //            {
        //                fireList.Add(item);
        //            }
        //        }
        //    }

        //    fireList.Shuffle();
        //    fireList.Swap(0, fireList.FindIndex(0, (NepalmFire f) => f.Position == cell));
        //    return fireList;
        //}
    }
}
