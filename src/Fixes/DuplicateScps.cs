using System;
using System.Linq;
using PlayerRoles;
using PlayerRoles.PlayableScps;
using PlayerRoles.RoleAssign;

namespace Stopgap.Fixes
{
    internal class DuplicateScps : HarmonyFix
    {
        protected override Type TargetType => typeof(ScpSpawner);

        protected override string TargetMethod => "get_MaxSpawnableScps";

        // allow_scp_overflow skips this limit altogether, so servers that want duplicates still get them.
        private static void Postfix(ref int __result) =>
            __result = PlayerRoleLoader.AllRoles.Values.Count(x => x is ISpawnableScp scp && scp.AllowFallback);
    }
}
