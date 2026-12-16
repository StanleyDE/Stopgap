using System;
using System.Reflection;
using HarmonyLib;

namespace Stopgap
{
    internal abstract class HarmonyFix : Fix
    {
        private Harmony _harmony;

        protected abstract Type TargetType { get; }

        protected abstract string TargetMethod { get; }

        public override void Enable()
        {
            MethodInfo target = AccessTools.DeclaredMethod(TargetType, TargetMethod)
                ?? throw new MissingMethodException(TargetType.Name, TargetMethod);

            MethodInfo prefix = AccessTools.DeclaredMethod(GetType(), "Prefix");
            MethodInfo postfix = AccessTools.DeclaredMethod(GetType(), "Postfix");

            _harmony = new Harmony("stopgap." + GetType().Name);
            _harmony.Patch(
                target,
                prefix == null ? null : new HarmonyMethod(prefix),
                postfix == null ? null : new HarmonyMethod(postfix));
        }

        public override void Disable() => _harmony?.UnpatchAll(_harmony.Id);
    }
}
