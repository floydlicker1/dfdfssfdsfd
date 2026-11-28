using System;
using System.Windows;
using System.Windows.Media;
using ZexroCrosshair.Models;

namespace ZexroCrosshair.Rendering
{
    public static class CrosshairRenderer
    {
        public static GeometryGroup Build(CrosshairSettings s, double size)
        {
            var g = new GeometryGroup { FillRule = FillRule.Nonzero };
            double c = size / 2;
            double len = Math.Max(1, s.Size * 3);
            double gap = Math.Max(0, s.Gap * 2);

            void Arm(double x1, double y1, double x2, double y2) =>
                g.Children.Add(new LineGeometry(new Point(x1, y1), new Point(x2, y2)));

            switch (s.Shape)
            {
                case CrosshairShape.Cross:
                    Arm(c, c - gap, c, c - gap - len);
                    Arm(c, c + gap, c, c + gap + len);
                    Arm(c - gap, c, c - gap - len, c);
                    Arm(c + gap, c, c + gap + len, c);
                    break;
                case CrosshairShape.TStyle:
                    Arm(c, c - gap, c, c - gap - len);
                    Arm(c - gap, c, c - gap - len, c);
                    Arm(c + gap, c, c + gap + len, c);
                    break;
                case CrosshairShape.X:
                    double d = (gap + len) * 0.7071;
                    Arm(c - d, c - d, c - gap * 0.7071, c - gap * 0.7071);
                    Arm(c + gap * 0.7071, c + gap * 0.7071, c + d, c + d);
                    Arm(c + d, c - d, c + gap * 0.7071, c - gap * 0.7071);
                    Arm(c - gap * 0.7071, c + gap * 0.7071, c - d, c + d);
                    break;
                case CrosshairShape.Chevron:
                    Arm(c, c - gap, c - gap - len * 0.6, c - gap - len);
                    Arm(c, c - gap, c + gap + len * 0.6, c - gap - len);
                    break;
                case CrosshairShape.Circle:
                    g.Children.Add(new EllipseGeometry(new Point(c, c), s.Radius, s.Radius));
                    break;
                case CrosshairShape.Square:
                    g.Children.Add(new RectangleGeometry(
                        new Rect(c - s.Radius, c - s.Radius, s.Radius * 2, s.Radius * 2)));
                    break;
            }

            if (s.HasDot)
                g.Children.Add(new EllipseGeometry(new Point(c, c), s.DotSize / 2, s.DotSize / 2));

            return g;
        }
    }
}