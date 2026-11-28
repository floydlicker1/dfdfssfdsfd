using System;

namespace ZexroCrosshair.Models
{
    public enum CrosshairShape { Cross, TStyle, Dot, Circle, Square, Chevron, X }

    public sealed class CrosshairSettings
    {
        public CrosshairShape Shape { get; set; } = CrosshairShape.Cross;
        public string Color { get; set; } = "#A020FF";
        public string OutlineColor { get; set; } = "#000000";
        public double Size { get; set; } = 4.0;
        public double Thickness { get; set; } = 1.0;
        public double Gap { get; set; } = 2.0;
        public double Outline { get; set; } = 0.5;
        public double OutlineThickness { get; set; } = 1.0;
        public double Opacity { get; set; } = 1.0;
        public double DotSize { get; set; } = 2.0;
        public bool HasDot { get; set; } = true;
        public double Radius { get; set; } = 12;

        public CrosshairSettings Clone() => (CrosshairSettings)MemberwiseClone();
    }
}