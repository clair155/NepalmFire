using LudeonTK;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Verse;
using FireFlamework;

namespace NepalmFire
{
    public static class DebugTools
    {

        [DebugAction("General", null, false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static void AttachNepalmFire()
        {
            foreach (Thing item in Find.CurrentMap.thingGrid.ThingsAt(UI.MouseCell()).ToList())
            {
                item.TryAttachNepalmFire(1f, null);
            }
        }

        [DebugAction("General", null, false, false, false, false, false, 0, false, actionType = DebugActionType.ToolMap, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        private static DebugActionNode NepalmExplosion()
        {
            DebugActionNode node;
            node = new DebugActionNode("NepalmExplosion", DebugActionType.ToolMap, delegate
            {
                GenNepalmExplosion.DoExplosion(UI.MouseCell(), Find.CurrentMap, 4.9f, CF_DefOf.NepalmFlame, null, -1, -1f, null, null, null, null);
            });
            return node;
        }

    }
}
