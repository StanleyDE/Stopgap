using System;
using System.Collections.Generic;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Handlers;
using MapGeneration;

namespace Stopgap.Fixes
{
    internal class SurfaceRoomNames : Fix
    {
        // Early access added Hcz953 in the middle of RoomName. The surface prefabs still hold the
        // old numbers, so Gate A reads as Hcz953, the CASSIE room as SzGateB and so on.
        // Names are looked up as text so this does nothing on builds that got it right.
        private static readonly Dictionary<string, string> Expected = new Dictionary<string, string>
        {
            ["SZ_GATE_A"] = "SzGateA",
            ["SZ_GATE_B"] = "SzGateB",
            ["SZ_CASSIE_ROOM"] = "SzCassie",
            ["SZ_GARAGE"] = "SzGarage",
        };

        public override void Enable() => ServerEvents.MapGenerated += OnMapGenerated;

        public override void Disable() => ServerEvents.MapGenerated -= OnMapGenerated;

        private static void OnMapGenerated(MapGeneratedEventArgs ev)
        {
            foreach (RoomIdentifier room in RoomIdentifier.AllRoomIdentifiers)
            {
                if (room.Zone != FacilityZone.Surface)
                    continue;

                string prefab = room.gameObject.name.Replace("(Clone)", "").Trim();
                if (Expected.TryGetValue(prefab, out string name)
                    && Enum.TryParse(name, out RoomName correct))
                    room.Name = correct;
            }
        }
    }
}
