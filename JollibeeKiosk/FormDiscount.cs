using System;
using System.Drawing;
using System.Windows.Forms;
using JollibeeKiosk.Services;
using JollibeeKiosk.Models;

namespace JollibeeKiosk
{
    /// <summary>
    /// Screen 5 — PWD / Senior Citizen discount selection.
    /// Features clean aligned totals, modern flat radios, and redirects to payment selection.
    /// </summary>
    public partial class FormDiscount : Form
    {
        private readonly Form _opener;

        public FormDiscount(Form opener)
        {
            _opener = opener;
            InitializeComponent();
            SetupModernUI();
        }

        // ── Custom Setup ─────────────────────────────────────────────────
        private void SetupModernUI()
        {
            this.BackColor = UIStyle.LightBg;
            panelDCBody.BackColor = UIStyle.LightBg;

            // 1. Header Styling
            panelDCHeader.BackColor = Color.White;
            lblDCTitle.Text = "🎟️ Apply Discount";
            lblDCTitle.Font = UIStyle.GetHeaderFont(22f);
            lblDCTitle.ForeColor = UIStyle.DarkText;

            panelDCHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, 0, panelDCHeader.Height - 1, panelDCHeader.Width, panelDCHeader.Height - 1);
            };

            // 2. Body Options Box
            grpDiscountType.BackColor = Color.White;
            grpDiscountType.Font = UIStyle.GetSubHeaderFont(12f);
            grpDiscountType.ForeColor = UIStyle.RedPrimary;
            UIStyle.ApplyRoundedCorners(grpDiscountType, 16);

            grpDiscountType.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, grpDiscountType.Width - 1, grpDiscountType.Height - 1);
            };

            rbtnNoDiscount.Font = UIStyle.GetBodyFont(11.5f);
            rbtnNoDiscount.ForeColor = UIStyle.DarkText;
            rbtnNoDiscount.Cursor = Cursors.Hand;

            rbtnSeniorCitizen.Font = UIStyle.GetBodyFont(11.5f);
            rbtnSeniorCitizen.ForeColor = UIStyle.DarkText;
            rbtnSeniorCitizen.Cursor = Cursors.Hand;

            rbtnPWD.Font = UIStyle.GetBodyFont(11.5f);
            rbtnPWD.ForeColor = UIStyle.DarkText;
            rbtnPWD.Cursor = Cursors.Hand;

            // 3. Totals Text Styling
            lblDiscountPreview.Font = UIStyle.GetBodyFont(11f, FontStyle.Italic);
            lblDiscountPreview.ForeColor = UIStyle.MutedText;

            lblDCSubtotal.Font = UIStyle.GetBodyFont(12.5f);
            lblDCSubtotal.ForeColor = UIStyle.DarkText;

            lblDCDiscount.Font = UIStyle.GetBodyFont(12.5f, FontStyle.Bold);
            lblDCDiscount.ForeColor = UIStyle.RedPrimary;

            lblDCTotal.Font = UIStyle.GetHeaderFont(22f);
            lblDCTotal.ForeColor = UIStyle.RedPrimary;

            // 4. Footer Styling
            panelDCFooter.BackColor = Color.White;
            panelDCFooter.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, 0, 0, panelDCFooter.Width, 0);
            };

            btnBack.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            btnBack.ForeColor = UIStyle.MutedText;
            btnBack.BackColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.FlatAppearance.BorderColor = UIStyle.BorderColor;
            btnBack.Size = new Size(130, 44);
            UIStyle.ApplyRoundedCorners(btnBack, 22);

            btnConfirmOrder.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            btnConfirmOrder.BackColor = UIStyle.GreenSuccess;
            btnConfirmOrder.ForeColor = Color.White;
            btnConfirmOrder.FlatStyle = FlatStyle.Flat;
            btnConfirmOrder.FlatAppearance.BorderSize = 0;
            btnConfirmOrder.Size = new Size(240, 44);
            btnConfirmOrder.Text = "✅ PROCEED TO PAYMENT";
            UIStyle.ApplyRoundedCorners(btnConfirmOrder, 22);
        }

        // ── Form Load ────────────────────────────────────────────────────
        private void FormDiscount_Load(object sender, EventArgs e)
        {
            rbtnNoDiscount.Checked = true;
            RefreshDiscountTotals();
        }

        // ── Discount Preview Logic ────────────────────────────────────────
        private void RefreshDiscountTotals()
        {
            DiscountType selected = GetSelectedDiscount();

            decimal subtotal    = KioskSession.CurrentOrder.CalculateSubtotal();
            decimal discountAmt = KioskSession.CurrentOrder.ApplyDiscount(selected);
            decimal total       = subtotal - discountAmt;

            lblDCSubtotal.Text = $"Subtotal:        ₱{subtotal,10:F2}";
            lblDCDiscount.Text = $"Discount ({(selected == DiscountType.None ? "None" : "15%")}):   -₱{discountAmt,9:F2}";
            lblDCTotal.Text    = $"TOTAL:           ₱{total,10:F2}";

            lblDiscountPreview.Text = selected == DiscountType.None
                ? "No discount will be applied."
                : $"15% {selected} discount will be applied to your order.";
        }

        private DiscountType GetSelectedDiscount()
        {
            if (rbtnSeniorCitizen.Checked) return DiscountType.SeniorCitizen;
            if (rbtnPWD.Checked)           return DiscountType.PWD;
            return DiscountType.None;
        }

        // ── Button / Radio Events ─────────────────────────────────────────
        private void DiscountOption_CheckedChanged(object sender, EventArgs e)
        {
            RefreshDiscountTotals();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            _opener.Show();
            this.Close();
        }

        private void BtnConfirmOrder_Click(object sender, EventArgs e)
        {
            // Apply chosen discount in order session
            KioskSession.CurrentOrder.ApplyDiscount(GetSelectedDiscount());

            // Open payment method screen
            new FormPayment(this).Show();
            this.Hide();
        }
    }
}

