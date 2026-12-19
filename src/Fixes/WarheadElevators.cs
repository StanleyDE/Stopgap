using System.Collections.Generic;
using Interactables.Interobjects;
using LabApi.Events.Arguments.WarheadEvents;
using LabApi.Events.Handlers;
using MEC;
using PlayerRoles;
using PlayerRoles.FirstPersonControl;
using PlayerStatsSystem;

namespace Stopgap.Fixes
{
    internal class WarheadElevators : Fix
    {
        private CoroutineHandle _watch;

        public override void Enable() => WarheadEvents.Detonated += OnDetonated;

        public override void Disable()
        {
            WarheadEvents.Detonated -= OnDetonated;
            Timing.KillCoroutines(_watch);
        }

        // The warhead kills everyone inside an elevator and locks the doors, but a car that was
        // called a moment before keeps going. Anyone who jumps in after the blast rides it back
        // into the facility. Treat them like the ones who were inside when it went off.
        private void OnDetonated(WarheadDetonatedEventArgs ev)
        {
            Timing.KillCoroutines(_watch);
            _watch = Timing.RunCoroutine(Watch());
        }

        private static IEnumerator<float> Watch()
        {
            for (float time = 0; time < 20; time += 0.1f)
            {
                bool moving = false;

                foreach (ElevatorChamber chamber in ElevatorChamber.AllChambers)
                {
                    if (chamber.IsReady)
                        continue;

                    moving = true;
                    foreach (ReferenceHub hub in ReferenceHub.AllHubs)
                    {
                        if (hub.IsAlive() && hub.roleManager.CurrentRole is IFpcRole role
                            && !(role is IWarheadImmuneRole immune && immune.IsImmuneToWarhead())
                            && chamber.WorldspaceBounds.Contains(role.FpcModule.Position))
                            hub.playerStats.DealDamage(new WarheadDamageHandler());
                    }
                }

                if (!moving)
                    yield break;

                yield return Timing.WaitForSeconds(0.1f);
            }
        }
    }
}
