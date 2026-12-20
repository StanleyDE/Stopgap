using System.ComponentModel;

namespace Stopgap
{
    public class Config
    {
        [Description("SCPs can't break the glass in front of SCP-079's recontainment button.")]
        public bool Protect079Glass { get; set; } = true;

        [Description("Gives the surface rooms their right names again. Only does something on the early access build.")]
        public bool SurfaceRoomNames { get; set; } = true;

        [Description("Removes the surface pocket dimension exits inside the locked CASSIE building and next to the pit.")]
        public bool PocketExits { get; set; } = true;

        [Description("No two players get the same SCP at round start.")]
        public bool DuplicateScps { get; set; } = true;

        [Description("You can't ride an elevator back into the facility after the warhead goes off.")]
        public bool WarheadElevators { get; set; } = true;

        [Description("The surface backup generator no longer opens elevator doors with no elevator behind them.")]
        public bool ElevatorShafts { get; set; } = true;

        [Description("Overcharging the Micro H.I.D. also kills you while wearing SCP-1344.")]
        public bool MicroOvercharge { get; set; } = true;

        [Description("Reuse third-person keycard models instead of piling up a new one on every equip.")]
        public bool KeycardLeak { get; set; } = true;
    }
}
