using System;
using System.Reflection;
using HarmonyLib;

namespace Stopgap
{
    internal abstract class Fix
    {
        private const BindingFlags Declared = BindingFlags.Instance | BindingFlags.Static
            | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

        public abstract void Enable();

        public abstract void Disable();

        // Mono only complains about a missing game member when that line runs. Reading the
        // method bodies resolves every reference, so a broken fix is caught at startup.
        public void CheckReferences()
        {
            CheckReferences(GetType());

            foreach (Type nested in GetType().GetNestedTypes(Declared))
                CheckReferences(nested);
        }

        protected static FieldInfo Field(Type type, string name) =>
            type.GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)
            ?? throw new MissingFieldException(type.Name, name);

        private static void CheckReferences(Type type)
        {
            foreach (MethodInfo method in type.GetMethods(Declared))
                PatchProcessor.ReadMethodBody(method);
        }
    }
}
