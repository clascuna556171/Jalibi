using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace JollibeeKiosk.Services
{
    public static class UIStyle
    {
        // ── Color Palette ────────────────────────────────────────────────
        public static readonly Color RedPrimary = Color.FromArgb(227, 24, 55);    // #E31837
        public static readonly Color RedDark = Color.FromArgb(122, 12, 27);      // #7A0C1B
        public static readonly Color YellowAccent = Color.FromArgb(255, 199, 44); // #FFC72C
        public static readonly Color YellowDark = Color.FromArgb(120, 15, 5);      // Text color on yellow
        public static readonly Color DarkText = Color.FromArgb(33, 33, 33);
        public static readonly Color MutedText = Color.FromArgb(120, 120, 120);
        public static readonly Color LightBg = Color.FromArgb(248, 249, 250);
        public static readonly Color BorderColor = Color.FromArgb(224, 224, 224);
        public static readonly Color GreenSuccess = Color.FromArgb(46, 125, 50);
        public static readonly Color GreenDark = Color.FromArgb(27, 94, 32);

        // ── Typography ───────────────────────────────────────────────────
        public static Font GetHeaderFont(float size = 20f) => new Font("Arial Rounded MT Bold", size, FontStyle.Bold);
        public static Font GetSubHeaderFont(float size = 14f) => new Font("Segoe UI", size, FontStyle.Bold);
        public static Font GetBodyFont(float size = 11f, FontStyle style = FontStyle.Regular) => new Font("Segoe UI", size, style);
        public static Font GetSmallFont(float size = 9f, FontStyle style = FontStyle.Regular) => new Font("Segoe UI", size, style);

        // ── PInvoke Rounded Region helper ───────────────────────────────
        [DllImport("gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect,
            int nTopRect,
            int nRightRect,
            int nBottomRect,
            int nWidthEllipse,
            int nHeightEllipse
        );

        /// <summary>
        /// Clips the control region to render rounded corners.
        /// </summary>
        public static void ApplyRoundedCorners(Control control, int radius)
        {
            control.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, control.Width, control.Height, radius, radius));
            // Hook to SizeChanged to re-apply region if resized
            control.SizeChanged += (sender, e) =>
            {
                if (control.Width > 0 && control.Height > 0)
                {
                    control.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, control.Width, control.Height, radius, radius));
                }
            };
        }

        /// <summary>
        /// Paints a beautiful vertical Jollibee Red gradient onto the control.
        /// </summary>
        public static void PaintRedGradient(object? sender, PaintEventArgs e)
        {
            if (sender is Control ctrl)
            {
                using var brush = new LinearGradientBrush(ctrl.ClientRectangle, RedPrimary, RedDark, LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(brush, ctrl.ClientRectangle);
            }
        }

        /// <summary>
        /// Paints a dark semi-transparent gradient at the bottom of the screen (attract overlay).
        /// </summary>
        public static void PaintBottomDarkGradient(object? sender, PaintEventArgs e)
        {
            if (sender is Control ctrl)
            {
                int height = ctrl.Height / 3;
                var rect = new Rectangle(0, ctrl.Height - height, ctrl.Width, height);
                using var brush = new LinearGradientBrush(rect, Color.FromArgb(0, 0, 0, 0), Color.FromArgb(180, 0, 0, 0), LinearGradientMode.Vertical);
                e.Graphics.FillRectangle(brush, rect);
            }
        }
    }
}
