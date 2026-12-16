using System;
using System.Linq;
using InventorySystem;
using InventorySystem.Items.MicroHID.Modules;
using InventorySystem.Items.Usables.Scp1344;

namespace Stopgap.Fixes
{
    internal class MicroOvercharge : HarmonyFix
    {
        protected override Type TargetType => typeof(ChargeFireModeModule);

        protected override string TargetMethod => "ExplodePlayer";

        // ExplodePlayer drops items one by one and expects a pickup each time. Worn goggles
        // return null, which throws before the damage is dealt. ServerDropEverything can take them off.
        private static void Prefix(ReferenceHub hub)
        {
            if (hub.inventory.UserInventory.Items.Values.Any(x => x is Scp1344Item goggles && IsStuckOn(goggles)))
                hub.inventory.ServerDropEverything();
        }

        private static bool IsStuckOn(Scp1344Item goggles) =>
            goggles.IsWorn || goggles.Status == Scp1344Status.CancelingDeactivation;
    }
}
