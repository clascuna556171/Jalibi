using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using JollibeeKiosk.Services;
using JollibeeKiosk.Models;

namespace JollibeeKiosk
{
    /// <summary>
    /// Screen 2 — Lets the customer choose Dine In or Take Out.
    /// Features large square card options with hover and selection animations.
    /// </summary>
    public partial class FormOrderType : Form
    {
        private readonly Form _opener;

        public FormOrderType(Form opener)
        {
            _opener = opener;
            InitializeComponent();
            SetupModernUI();
        }

        // ── Custom Setup ─────────────────────────────────────────────────
        private void SetupModernUI()
        {
            this.BackColor = UIStyle.LightBg;

            // 1. Header Styling
            panelHeader.BackColor = Color.White;
            lblTitle.Text = "Where will you be eating today?";
            lblTitle.Font = UIStyle.GetHeaderFont(24f);
            lblTitle.ForeColor = UIStyle.DarkText;

            // Paint bottom border under header
            panelHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, 0, panelHeader.Height - 1, panelHeader.Width, panelHeader.Height - 1);
            };

            // 2. Dine-In Card Styling
            StyleCardButton(btnDineIn, "🍽️\n\nDine In", "Eat inside our clean restaurant");
            
            // 3. Take-Out Card Styling
            StyleCardButton(btnTakeOut, "🥡\n\nTake Out", "Take your hot meals home");

            // 4. Back Button Styling
            btnBack.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            btnBack.ForeColor = UIStyle.MutedText;
            btnBack.BackColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.FlatAppearance.BorderColor = UIStyle.BorderColor;
            btnBack.Size = new Size(130, 45);
            UIStyle.ApplyRoundedCorners(btnBack, 22);
        }

        private void StyleCardButton(Button btn, string title, string subtitle)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.White;
            btn.ForeColor = UIStyle.DarkText;
            btn.Font = UIStyle.GetHeaderFont(20f);
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = UIStyle.BorderColor;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 253, 235); // Soft yellow highlight
            btn.FlatAppearance.MouseDownBackColor = UIStyle.YellowAccent;
            btn.Cursor = Cursors.Hand;

            // Set up dual line text
            btn.Text = title;

            // Apply round region to the card
            UIStyle.ApplyRoundedCorners(btn, 24);

            // Add custom border painting or hover events
            btn.MouseEnter += (s, e) => { btn.FlatAppearance.BorderColor = UIStyle.YellowAccent; };
            btn.MouseLeave += (s, e) => { btn.FlatAppearance.BorderColor = UIStyle.BorderColor; };
        }

        // ── Click Interactions with Highlights ───────────────────────────
        private async void BtnDineIn_Click(object sender, EventArgs e)
        {
            // Flash highlight
            btnDineIn.BackColor = UIStyle.YellowAccent;
            btnDineIn.FlatAppearance.BorderColor = UIStyle.YellowAccent;
            btnDineIn.Refresh();
            
            await Task.Delay(250); // Highlight duration before transition

            KioskSession.CurrentOrder.OrderType = OrderType.DineIn;
            new FormMenu(this).Show();
            
            this.Hide();
            btnDineIn.BackColor = Color.White; // Reset background for back navigation
            btnDineIn.FlatAppearance.BorderColor = UIStyle.BorderColor;
        }

        private async void BtnTakeOut_Click(object sender, EventArgs e)
        {
            // Flash highlight
            btnTakeOut.BackColor = UIStyle.YellowAccent;
            btnTakeOut.FlatAppearance.BorderColor = UIStyle.YellowAccent;
            btnTakeOut.Refresh();
            
            await Task.Delay(250);

            KioskSession.CurrentOrder.OrderType = OrderType.TakeOut;
            new FormMenu(this).Show();
            
            this.Hide();
            btnTakeOut.BackColor = Color.White;
            btnTakeOut.FlatAppearance.BorderColor = UIStyle.BorderColor;
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            _opener.Show();
            this.Close();
        }
    }
}

