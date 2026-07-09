using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using JollibeeKiosk.Services;

namespace JollibeeKiosk
{
    /// <summary>
    /// Screen 6 — Payment Selection Screen.
    /// Features E-wallet, Card, and Cash Counter selections, with arrow indicators directing user focus.
    /// </summary>
    public partial class FormPayment : Form
    {
        private readonly Form _opener;
        private System.Windows.Forms.Timer? _flashTimer;
        private bool _flashState = false;

        public FormPayment(Form opener)
        {
            _opener = opener;
            InitializeComponent();
            SetupModernUI();
        }

        private void SetupModernUI()
        {
            this.BackColor = UIStyle.LightBg;

            // 1. Header border
            panelHeader.BackColor = Color.White;
            lblTitle.Font = UIStyle.GetHeaderFont(24f);
            lblTitle.ForeColor = UIStyle.DarkText;

            panelHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, 0, panelHeader.Height - 1, panelHeader.Width, panelHeader.Height - 1);
            };

            // 2. Buttons cards
            StylePaymentCard(btnCard);
            StylePaymentCard(btnEWallet);
            StylePaymentCard(btnCounter);

            // 3. Footer border
            panelFooter.BackColor = Color.White;
            panelFooter.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, 0, 0, panelFooter.Width, 0);
            };

            // 4. Back button styling
            btnBack.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            btnBack.ForeColor = UIStyle.MutedText;
            btnBack.BackColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.FlatAppearance.BorderColor = UIStyle.BorderColor;
            UIStyle.ApplyRoundedCorners(btnBack, 22);

            // 5. Setup visual flashing terminal label
            lblTerminalArrow.Font = UIStyle.GetSubHeaderFont(15f);
            lblTerminalArrow.ForeColor = UIStyle.RedPrimary;
            lblTerminalArrow.BackColor = Color.FromArgb(254, 242, 242);
            UIStyle.ApplyRoundedCorners(lblTerminalArrow, 16);

            // 6. Setup Flash Timer
            _flashTimer = new System.Windows.Forms.Timer();
            _flashTimer.Interval = 350;
            _flashTimer.Tick += (s, e) =>
            {
                _flashState = !_flashState;
                lblTerminalArrow.ForeColor = _flashState ? UIStyle.RedPrimary : UIStyle.YellowAccent;
                lblTerminalArrow.BackColor = _flashState ? Color.FromArgb(254, 242, 242) : Color.FromArgb(255, 253, 235);
            };
        }

        private void StylePaymentCard(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = Color.White;
            btn.ForeColor = UIStyle.DarkText;
            btn.Font = UIStyle.GetSubHeaderFont(16f);
            btn.FlatAppearance.BorderSize = 2;
            btn.FlatAppearance.BorderColor = UIStyle.BorderColor;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 253, 235);
            btn.FlatAppearance.MouseDownBackColor = UIStyle.YellowAccent;
            btn.Cursor = Cursors.Hand;

            UIStyle.ApplyRoundedCorners(btn, 24);

            btn.MouseEnter += (s, e) => { btn.FlatAppearance.BorderColor = UIStyle.YellowAccent; };
            btn.MouseLeave += (s, e) => { btn.FlatAppearance.BorderColor = UIStyle.BorderColor; };
        }

        // ── Selection Interactions ───────────────────────────────────────
        private async void BtnCard_Click(object sender, EventArgs e)
        {
            DisableAllOptionButtons();
            btnCard.BackColor = UIStyle.YellowAccent;
            btnCard.FlatAppearance.BorderColor = UIStyle.YellowAccent;

            lblTerminalArrow.Text = "↓↓↓  PLEASE INSERT OR TAP YOUR CARD IN THE TERMINAL BELOW  ↓↓↓";
            lblTerminalArrow.Visible = true;
            _flashTimer?.Start();

            await Task.Delay(2500); // Allow animation to run

            _flashTimer?.Stop();
            NavigateToReceipt();
        }

        private async void BtnEWallet_Click(object sender, EventArgs e)
        {
            DisableAllOptionButtons();
            btnEWallet.BackColor = UIStyle.YellowAccent;
            btnEWallet.FlatAppearance.BorderColor = UIStyle.YellowAccent;

            lblTerminalArrow.Text = "↓↓↓  PLEASE SCAN GCASH / MAYA QR ON THE TERMINAL BELOW  ↓↓↓";
            lblTerminalArrow.Visible = true;
            _flashTimer?.Start();

            await Task.Delay(2500);

            _flashTimer?.Stop();
            NavigateToReceipt();
        }

        private async void BtnCounter_Click(object sender, EventArgs e)
        {
            DisableAllOptionButtons();
            btnCounter.BackColor = UIStyle.YellowAccent;
            btnCounter.FlatAppearance.BorderColor = UIStyle.YellowAccent;

            lblTerminalArrow.Text = "↓↓↓  PLEASE PROCEED TO THE COUNTER TO SETTLE CASH PAYMENT  ↓↓↓";
            lblTerminalArrow.Visible = true;
            _flashTimer?.Start();

            await Task.Delay(2500);

            _flashTimer?.Stop();
            NavigateToReceipt();
        }

        private void DisableAllOptionButtons()
        {
            btnCard.Enabled = false;
            btnEWallet.Enabled = false;
            btnCounter.Enabled = false;
            btnBack.Enabled = false;
        }

        private void NavigateToReceipt()
        {
            new FormReceipt(this).Show();
            this.Hide();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            _flashTimer?.Stop();
            _flashTimer?.Dispose();
            _opener.Show();
            this.Close();
        }
    }
}
