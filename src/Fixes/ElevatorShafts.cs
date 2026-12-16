using Interactables.Interobjects;
using Interactables.Interobjects.DoorUtils;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Handlers;
using MapGeneration;
using MapGeneration.Distributors;

namespace Stopgap.Fixes
{
    internal class ElevatorShafts : Fix
    {
        public override void Enable() => ServerEvents.GeneratorActivated += OnGeneratorActivated;

        public override void Disable() => ServerEvents.GeneratorActivated -= OnGeneratorActivated;

        // The generator force-opens every surface door, elevator doors included. Arriving
        // elevators open their door even while it's locked, so closing these traps nobody.
        private static void OnGeneratorActivated(GeneratorActivatedEventArgs ev)
        {
            if (!(ev.Generator.Base is EmergencyGenerator))
                return;

            foreach (ElevatorChamber chamber in ElevatorChamber.AllChambers)
            {
                foreach (ElevatorDoor door in ElevatorDoor.GetDoorsForGroup(chamber.AssignedGroup))
                {
                    if (door.IsInZone(FacilityZone.Surface) && !IsCarAt(chamber, door))
                        door.NetworkTargetState = false;
                }
            }
        }

        private static bool IsCarAt(ElevatorChamber chamber, ElevatorDoor door) =>
            chamber.DestinationDoor == door
            && (chamber.IsReady || chamber.CurSequence == ElevatorChamber.ElevatorSequence.DoorOpening);
    }
}
