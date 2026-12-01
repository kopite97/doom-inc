using System;
namespace DoomInc.Prototype
{
    public sealed class HealthState
    {
        public int Maximum { get; }
        public int Current { get; private set; }
        public HealthState(int maximum, int current)
        { if (maximum <= 0 || current < 0 || current > maximum) throw new ArgumentOutOfRangeException(); Maximum = maximum; Current = current; }
        public void ApplyDamage(int amount)
        { if (amount < 0) throw new ArgumentOutOfRangeException(nameof(amount)); Current = amount >= Current ? 0 : Current - amount; }
    }
}
