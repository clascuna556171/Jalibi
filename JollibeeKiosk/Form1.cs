using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using JollibeeKiosk.Services;

namespace JollibeeKiosk
{
    /// <summary>
    /// Screen 1 — Welcome / Splash Screen.
    /// Shows Jollibee branding and the "Tap to Order" button.
    /// </summary>
    public partial class Form1 : Form
    {
        // ── Controls & Timers ─────────────────────────────────────────────
        private System.Windows.Forms.Timer? pulseTimer;
        private Button? btnLanguage;
        private Button? btnAccessibility;

        // ── State variables for layout ───────────────────────────────────
        private readonly Dictionary<Control, int> _originalY = new();
        private bool _isAccessibilityMode = false;
        private int _startBtnYOffset = 0;

        // Pulsing button state
        private bool _pulseState = false;
        private readonly Point _btnOriginalLocation = new Point(300, 390);
        private readonly Size _btnOriginalSize = new Size(400, 88);

        // ── Constructor ──────────────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();
            SetupModernUI();
        }

        // ── Custom Setup ─────────────────────────────────────────────────
        private void SetupModernUI()
        {
            // 1. Set form options
            this.DoubleBuffered = true;
            this.Paint += UIStyle.PaintRedGradient;
            this.Paint += UIStyle.PaintBottomDarkGradient;

            // 2. Custom fonts and branding colors
            lblBrand.Font = UIStyle.GetHeaderFont(56f);
            lblBrand.ForeColor = Color.White;

            lblTagline.Font = UIStyle.GetBodyFont(16f, FontStyle.Italic);
            lblTagline.ForeColor = UIStyle.YellowAccent;

            lblSubtitle.Font = UIStyle.GetBodyFont(12f);
            lblSubtitle.ForeColor = Color.FromArgb(255, 195, 175);

            // 3. Style CTA Button
            btnStartOrder.BackColor = UIStyle.YellowAccent;
            btnStartOrder.ForeColor = UIStyle.YellowDark;
            btnStartOrder.Font = UIStyle.GetHeaderFont(18f);
            btnStartOrder.FlatStyle = FlatStyle.Flat;
            btnStartOrder.FlatAppearance.BorderSize = 0;
            UIStyle.ApplyRoundedCorners(btnStartOrder, btnStartOrder.Height / 2);

            // 4. Record initial positions for Accessibility shift
            _originalY[lblBeeEmoji] = lblBeeEmoji.Top;
            _originalY[lblBrand] = lblBrand.Top;
            _originalY[lblTagline] = lblTagline.Top;
            _originalY[lblSubtitle] = lblSubtitle.Top;
            _originalY[btnStartOrder] = btnStartOrder.Top;

            // 5. Add Language Selector
            btnLanguage = new Button
            {
                Text = "🌐 EN / TL",
                Font = UIStyle.GetBodyFont(11f, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 255, 255, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(130, 45),
                Location = new Point(40, 630),
                Cursor = Cursors.Hand
            };
            btnLanguage.FlatAppearance.BorderSize = 0;
            UIStyle.ApplyRoundedCorners(btnLanguage, 22);
            btnLanguage.Click += BtnLanguage_Click;
            this.Controls.Add(btnLanguage);

            // 6. Add Accessibility/Wheelchair Button
            btnAccessibility = new Button
            {
                Text = "♿ Accessibility",
                Font = UIStyle.GetBodyFont(11f, FontStyle.Bold),
                BackColor = Color.FromArgb(40, 255, 255, 255),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 45),
                Location = new Point(780, 630),
                Cursor = Cursors.Hand
            };
            btnAccessibility.FlatAppearance.BorderSize = 0;
            UIStyle.ApplyRoundedCorners(btnAccessibility, 22);
            btnAccessibility.Click += BtnAccessibility_Click;
            this.Controls.Add(btnAccessibility);

            // 7. Initialize Pulsing Timer
            pulseTimer = new System.Windows.Forms.Timer();
            pulseTimer.Interval = 600;
            pulseTimer.Tick += PulseTimer_Tick;
            pulseTimer.Start();
        }

        // ── Pulsing Animation ────────────────────────────────────────────
        private void PulseTimer_Tick(object? sender, EventArgs e)
        {
            if (btnStartOrder == null) return;
            
            _pulseState = !_pulseState;
            if (_pulseState)
            {
                btnStartOrder.Size = new Size(_btnOriginalSize.Width + 16, _btnOriginalSize.Height + 6);
                btnStartOrder.Location = new Point(_btnOriginalLocation.X - 8, _originalY[btnStartOrder] + _startBtnYOffset - 3);
                btnStartOrder.Font = UIStyle.GetHeaderFont(19f);
                btnStartOrder.BackColor = Color.FromArgb(255, 215, 64); // Slightly lighter yellow
            }
            else
            {
                btnStartOrder.Size = _btnOriginalSize;
                btnStartOrder.Location = new Point(_btnOriginalLocation.X, _originalY[btnStartOrder] + _startBtnYOffset);
                btnStartOrder.Font = UIStyle.GetHeaderFont(18f);
                btnStartOrder.BackColor = UIStyle.YellowAccent;
            }
            UIStyle.ApplyRoundedCorners(btnStartOrder, btnStartOrder.Height / 2);
        }

        // ── Accessibility Mode Toggle ────────────────────────────────────
        private void BtnAccessibility_Click(object? sender, EventArgs e)
        {
            _isAccessibilityMode = !_isAccessibilityMode;
            _startBtnYOffset = _isAccessibilityMode ? 100 : 0;

            // Shift branding controls down
            lblBeeEmoji.Top = _originalY[lblBeeEmoji] + _startBtnYOffset;
            lblBrand.Top = _originalY[lblBrand] + _startBtnYOffset;
            lblTagline.Top = _originalY[lblTagline] + _startBtnYOffset;
            lblSubtitle.Top = _originalY[lblSubtitle] + _startBtnYOffset;

            // Shift start button
            if (btnStartOrder != null)
            {
                int targetY = _originalY[btnStartOrder] + _startBtnYOffset;
                if (_pulseState)
                {
                    btnStartOrder.Location = new Point(_btnOriginalLocation.X - 8, targetY - 3);
                }
                else
                {
                    btnStartOrder.Location = new Point(_btnOriginalLocation.X, targetY);
                }
            }

            if (btnAccessibility != null)
            {
                btnAccessibility.Text = _isAccessibilityMode ? "♿ Standard View" : "♿ Accessibility";
                btnAccessibility.BackColor = _isAccessibilityMode ? Color.FromArgb(80, 255, 255, 255) : Color.FromArgb(40, 255, 255, 255);
            }
        }

        // ── Language Toggle ──────────────────────────────────────────────
        private void BtnLanguage_Click(object? sender, EventArgs e)
        {
            if (btnLanguage == null) return;

            if (btnLanguage.Text == "🌐 EN / TL")
            {
                btnLanguage.Text = "🌐 TL / EN";
                lblSubtitle.Text = "Piliin ang paborito mong pagkain, bagong luto para sa iyo.";
                btnStartOrder.Text = "🛒   MAG-ORDER NA";
            }
            else
            {
                btnLanguage.Text = "🌐 EN / TL";
                lblSubtitle.Text = "Order your favorites, freshly made just for you.";
                btnStartOrder.Text = "🛒   TAP TO ORDER";
            }
        }

        // ── Button Events ────────────────────────────────────────────────
        private void BtnStartOrder_Click(object sender, EventArgs e)
        {
            if (pulseTimer != null)
            {
                pulseTimer.Stop();
            }
            KioskSession.StartNewOrder();          // 1. Fresh order
            new FormOrderType(this).Show();        // 2. Open next screen
            this.Hide();                           // 3. Hide this screen
        }

        // Stop timer when hidden to save CPU, resume on show
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (this.Visible)
            {
                pulseTimer?.Start();
            }
            else
            {
                pulseTimer?.Stop();
            }
        }
    }
}

