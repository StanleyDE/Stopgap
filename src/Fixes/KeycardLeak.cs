using System;
using System.Collections.Generic;
using InventorySystem.Items.Keycards;

namespace Stopgap.Fixes
{
    internal class KeycardLeak : HarmonyFix
    {
        protected override Type TargetType => typeof(KeycardThirdpersonItem);

        protected override string TargetMethod => "SpawnKeycard";

        // SpawnKeycard looks for an earlier model in _prevInstances, but nothing ever gets added to it.
        private static void Postfix(KeycardGfx template, KeycardGfx ____lastInstance, Dictionary<KeycardGfx, KeycardGfx> ____prevInstances) =>
            ____prevInstances[template] = ____lastInstance;
    }
}
