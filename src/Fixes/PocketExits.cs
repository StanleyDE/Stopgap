using System.Linq;
using LabApi.Events.Handlers;
using MapGeneration;
using PlayerRoles.FirstPersonControl;
using PlayerRoles.PlayableScps.Scp106;
using UnityEngine;

namespace Stopgap.Fixes
{
    internal class PocketExits : Fix
    {
        public override void Enable() => ServerEvents.RoundStarted += OnRoundStarted;

        public override void Disable() => ServerEvents.RoundStarted -= OnRoundStarted;

        // The game caches exits per zone on first use and clears the cache on map generation,
        // so trimming it once per round is enough.
        private static void OnRoundStarted()
        {
            Pose[] exits = Scp106PocketExitFinder.GetPosesForZone(FacilityZone.Surface);
            Pose[] safe = exits.Where(x => !IsInCassie(x) && !FacesPit(x)).ToArray();

            if (safe.Length > 0)
                Scp106PocketExitFinder.PosesForZoneCache[FacilityZone.Surface] = safe;
        }

        // Checked by prefab, because the room names on the surface are off by one in early access.
        private static bool IsInCassie(Pose exit) =>
            exit.position.TryGetRoom(out RoomIdentifier room) && room.gameObject.name.StartsWith("SZ_CASSIE_ROOM");

        // Players come out up to 45 m from the door, on either side of it. One garage door has
        // a narrow ledge and then the pit, and about half of those exits miss the ledge.
        private static bool FacesPit(Pose exit) =>
            SeesPit(exit.position, exit.forward) || SeesPit(exit.position, -exit.forward);

        private static bool SeesPit(Vector3 door, Vector3 direction) =>
            Physics.Raycast(door + Vector3.up, direction, out RaycastHit hit, 45f, FpcStateProcessor.Mask)
            && hit.collider.GetComponentInParent<PitKiller>() != null;
    }
}
