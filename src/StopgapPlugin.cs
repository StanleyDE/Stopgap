using System;
using System.Collections.Generic;
using LabApi.Features.Console;
using LabApi.Loader.Features.Plugins;
using Stopgap.Fixes;

namespace Stopgap
{
    public class StopgapPlugin : Plugin<Config>
    {
        private readonly List<Fix> _active = new List<Fix>();

        public override string Name => "Stopgap";

        public override string Description => "Fixes for SCP:SL 15.0 bugs that Northwood hasn't patched yet.";

        public override string Author => "StanleyDE";

        public override Version Version => new Version(1, 3, 0);

        public override Version RequiredApiVersion => new Version(2, 0, 0);

        public override void Enable()
        {
            TryEnable(Config.Protect079Glass, nameof(Config.Protect079Glass), () => new Protect079Glass());
            TryEnable(Config.SurfaceRoomNames, nameof(Config.SurfaceRoomNames), () => new SurfaceRoomNames());
            TryEnable(Config.PocketExits, nameof(Config.PocketExits), () => new PocketExits());
            TryEnable(Config.DuplicateScps, nameof(Config.DuplicateScps), () => new DuplicateScps());
            TryEnable(Config.WarheadElevators, nameof(Config.WarheadElevators), () => new WarheadElevators());
            TryEnable(Config.ElevatorShafts, nameof(Config.ElevatorShafts), () => new ElevatorShafts());
            TryEnable(Config.MicroOvercharge, nameof(Config.MicroOvercharge), () => new MicroOvercharge());
            TryEnable(Config.KeycardLeak, nameof(Config.KeycardLeak), () => new KeycardLeak());
        }

        public override void Disable()
        {
            foreach (Fix fix in _active)
                fix.Disable();

            _active.Clear();
        }

        private void TryEnable(bool wanted, string name, Func<Fix> create)
        {
            if (!wanted)
                return;

            try
            {
                Fix fix = create();
                fix.CheckReferences();
                fix.Enable();
                _active.Add(fix);
            }
            catch (Exception e)
            {
                Logger.Warn($"{name} is off, it doesn't match this game version: {e.Message}");
            }
        }
    }
}
