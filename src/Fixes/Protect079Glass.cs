using System.Reflection;
using LabApi.Events.Handlers;
using MapGeneration.Spawnables;
using PlayerRoles.PlayableScps.Scp079;
using UnityEngine;

namespace Stopgap.Fixes
{
    // 14.2.9 shipped this pane with _preventScpDamage set. 15.0 lost the flag on the prefab.
    internal class Protect079Glass : Fix
    {
        private readonly FieldInfo _glass = Field(typeof(Scp079Recontainer), "_activatorGlass");
        private readonly FieldInfo _preventScpDamage = Field(typeof(BreakableGlass), "_preventScpDamage");

        public override void Enable() => ServerEvents.RoundStarted += OnRoundStarted;

        public override void Disable() => ServerEvents.RoundStarted -= OnRoundStarted;

        private void OnRoundStarted()
        {
            foreach (Scp079Recontainer recontainer in Object.FindObjectsByType<Scp079Recontainer>())
                _preventScpDamage.SetValue(_glass.GetValue(recontainer), true);
        }
    }
}
