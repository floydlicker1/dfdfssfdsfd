using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using ZexroCrosshair.Models;
using ZexroCrosshair.Rendering;

namespace ZexroCrosshair
{
    public partial class OverlayWindow : Window
    {
        private const int GWL_EXSTYLE = -20;
        private const int WS_EX_TRANSPARENT = 0x20;
        private const int WS_EX_LAYERED = 0x80000;
        private const int WS_EX_TOOLWINDOW = 0x80;
        private const int WS_EX_NOACTIVATE = 0x08000000;

        [DllImport("user32.dll")] private static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll")] private static extern int SetWindowLong(IntPtr h, int i, int v);

        private const double Canvas = 160;
        private CrosshairSettings _s = new();

        public OverlayWindow()
        {
            InitializeComponent();
            SourceInitialized += (_, __) => ApplyClickThrough(true);
            Render();
        }

        public void ApplyClickThrough(bool on)
        {
            var h = new WindowInteropHelper(this).Handle;
            int ex = GetWindowLong(h, GWL_EXSTYLE);
            ex |= WS_EX_LAYERED | WS_EX_TOOLWINDOW;
            if (on) ex |= WS_EX_TRANSPARENT | WS_EX_NOACTIVATE;
            else ex &= ~(WS_EX_TRANSPARENT | WS_EX_NOACTIVATE);
            SetWindowLong(h, GWL_EXSTYLE, ex);
        }

        public void Apply(CrosshairSettings s) { _s = s; Render(); }

        public void MoveTo(double left, double top) { Left = left; Top = top; }

        private void Render()
        {
            var geo = CrosshairRenderer.Build(_s, Canvas);
            ColorPath.Data = geo;
            ColorPath.StrokeThickness = Math.Max(1, _s.Thickness);
            ColorPath.Stroke = Brush(_s.Color);

            OutlinePath.Data = geo;
            OutlinePath.StrokeThickness = Math.Max(0, _s.Thickness + _s.OutlineThickness * 2);
            OutlinePath.Stroke = _s.OutlineThickness > 0 ? Brush(_s.OutlineColor) : null;

            Dot.Width = _s.DotSize; Dot.Height = _s.DotSize;
            Dot.Fill = Brush(_s.Color);
            Dot.Visibility = _s.HasDot ? Visibility.Visible : Visibility.Collapsed;

            Opacity = _s.Opacity;
        }

        private static SolidColorBrush Brush(string hex)
        {
            var h = hex.TrimStart('#');
            byte a = 255, r = 0, g = 255, b = 0;
            if (h.Length == 8) { a = Convert.ToByte(h[..2], 16); h = h[2..]; }
            if (h.Length == 6)
            {
                r = Convert.ToByte(h[..2], 16);
                g = Convert.ToByte(h[2..4], 16);
                b = Convert.ToByte(h[4..], 16);
            }
            var br = new SolidColorBrush(Color.FromArgb(a, r, g, b));
            br.Freeze();
            return br;
        }
    }
}