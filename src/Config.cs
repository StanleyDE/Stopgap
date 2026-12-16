using System.ComponentModel;

namespace Stopgap
{
    public class Config
    {
        [Description("SCPs can't break the glass in front of SCP-079's recontainment button.")]
        public bool Protect079Glass { get; set; } = true;
    }
}
