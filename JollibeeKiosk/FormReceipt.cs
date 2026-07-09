// ============================================================
//  FormReceipt.cs  —  Screen 6: RECEIPT
//  Owner: Leader (Member 3)
//  (Member 2 formats the receipt text in ReceiptService.cs)
//
//  HOW THIS SCREEN WORKS:
//    Calls ReceiptService.GenerateReceipt(order) to get a
//    formatted receipt string, then puts it in a RichTextBox
//    so the customer can read it on screen.
//
//    RichTextBox is ideal for receipts because:
//      - It scrolls automatically if the text is long.
//      - It uses monospaced font (Courier New) for alignment.
//      - It is read-only (customer can't type in it).
//
//  KEY CONCEPT — "START NEW ORDER":
//    When the customer clicks "Start New Order", we need to:
//      1. Reset KioskSession for the next customer.
//      2. Find Form1 (which was hidden, not closed) and show it again.
//      3. Close ALL other forms in the chain (this form + all hidden forms).
//
//    Application.OpenForms — a list of ALL currently open/hidden forms.
//    We loop through it to find and close all non-Form1 forms.
// ============================================================
using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using JollibeeKiosk.Services;

namespace JollibeeKiosk
{
    /// <summary>
    /// Screen 7 — Receipt / Confirmation Screen.
    /// Displays a Jollibee success confirmation mascot, order number, and ticking countdown timer.
    /// </summary>
    public partial class FormReceipt : Form
    {
        private readonly Form _opener;

        // Custom UI items
        private Panel? panelConfirmation;
        private Label? lblThankYou;
        private Label? lblPreparing;
        private Label? lblOrderNoText;
        private Label? lblOrderNoValue;
        private Label? lblTakeReceipt;
        private Label? lblCountdown;

        private System.Windows.Forms.Timer? timerCountdown;
        private int _secondsRemaining = 10;
        private string _orderNumber = "#402";

        public FormReceipt(Form opener)
        {
            _opener = opener;
            InitializeComponent();
            SetupModernUI();
        }

        // ── Custom Setup ─────────────────────────────────────────────────
        private void SetupModernUI()
        {
            this.BackColor = UIStyle.LightBg;

            // 1. Header Styling (Success green strip)
            panelRCHeader.BackColor = UIStyle.GreenSuccess;
            lblRCTitle.Font = UIStyle.GetHeaderFont(22f);
            lblRCTitle.ForeColor = Color.White;
            lblRCTitle.Text = "✅  ORDER CONFIRMED!";

            // 2. Generate random order number for POS simulation
            _orderNumber = $"#{new Random().Next(100, 999)}";

            // 3. Create Left Confirmation Panel
            panelConfirmation = new Panel
            {
                Width = 520,
                Dock = DockStyle.Left,
                BackColor = UIStyle.LightBg,
                Padding = new Padding(20)
            };

            var lblMascot = new Label
            {
                Text = "🐝❤️",
                Font = new Font("Segoe UI Emoji", 64f),
                Location = new Point(20, 30),
                Size = new Size(480, 100),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblThankYou = new Label
            {
                Text = "Thank You!",
                Font = UIStyle.GetHeaderFont(32f),
                ForeColor = UIStyle.RedPrimary,
                Location = new Point(20, 140),
                Size = new Size(480, 55),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblPreparing = new Label
            {
                Text = "Your order is being prepared with care.",
                Font = UIStyle.GetBodyFont(13f, FontStyle.Bold),
                ForeColor = UIStyle.DarkText,
                Location = new Point(20, 205),
                Size = new Size(480, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblOrderNoText = new Label
            {
                Text = "YOUR ORDER NUMBER IS",
                Font = UIStyle.GetBodyFont(10f, FontStyle.Bold),
                ForeColor = UIStyle.MutedText,
                Location = new Point(20, 260),
                Size = new Size(480, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblOrderNoValue = new Label
            {
                Text = _orderNumber,
                Font = UIStyle.GetHeaderFont(54f),
                ForeColor = UIStyle.RedPrimary,
                Location = new Point(20, 290),
                Size = new Size(480, 85),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblTakeReceipt = new Label
            {
                Text = "Please take your printed receipt below.",
                Font = UIStyle.GetBodyFont(12f, FontStyle.Italic),
                ForeColor = UIStyle.DarkText,
                Location = new Point(20, 390),
                Size = new Size(480, 30),
                TextAlign = ContentAlignment.MiddleCenter
            };

            lblCountdown = new Label
            {
                Text = $"Returning to welcome screen in {_secondsRemaining} seconds...",
                Font = UIStyle.GetBodyFont(10f),
                ForeColor = UIStyle.MutedText,
                Location = new Point(20, 440),
                Size = new Size(480, 25),
                TextAlign = ContentAlignment.MiddleCenter
            };

            panelConfirmation.Controls.Add(lblMascot);
            panelConfirmation.Controls.Add(lblThankYou);
            panelConfirmation.Controls.Add(lblPreparing);
            panelConfirmation.Controls.Add(lblOrderNoText);
            panelConfirmation.Controls.Add(lblOrderNoValue);
            panelConfirmation.Controls.Add(lblTakeReceipt);
            panelConfirmation.Controls.Add(lblCountdown);

            this.Controls.Add(panelConfirmation);

            // Re-order Z-index docking layout
            panelConfirmation.BringToFront();
            rtbReceipt.BringToFront();

            // Receipt Paper styling
            rtbReceipt.BackColor = Color.White;
            rtbReceipt.Font = new Font("Courier New", 10.5f);
            rtbReceipt.Padding = new Padding(15);
            rtbReceipt.BorderStyle = BorderStyle.None;

            // Paint receipt frame borders
            rtbReceipt.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, rtbReceipt.Width - 1, rtbReceipt.Height - 1);
            };

            // 4. Style Footer
            panelRCFooter.BackColor = UIStyle.RedPrimary;
            btnNewOrder.Font = UIStyle.GetBodyFont(14f, FontStyle.Bold);
            btnNewOrder.BackColor = UIStyle.RedPrimary;
            btnNewOrder.ForeColor = Color.White;
            btnNewOrder.FlatStyle = FlatStyle.Flat;
            btnNewOrder.FlatAppearance.BorderSize = 0;
            btnNewOrder.Text = $"🔄  START NEW ORDER NOW ({_secondsRemaining}s)";

            // 5. Initialize countdown clock
            timerCountdown = new System.Windows.Forms.Timer();
            timerCountdown.Interval = 1000;
            timerCountdown.Tick += TimerCountdown_Tick;
            timerCountdown.Start();
        }

        // ── Form Load ────────────────────────────────────────────────────
        private void FormReceipt_Load(object sender, EventArgs e)
        {
            rtbReceipt.Text = ReceiptService.GenerateReceipt(KioskSession.CurrentOrder);
        }

        // ── Tick Countdown logic ─────────────────────────────────────────
        private void TimerCountdown_Tick(object? sender, EventArgs e)
        {
            _secondsRemaining--;
            if (lblCountdown != null)
            {
                lblCountdown.Text = $"Returning to welcome screen in {_secondsRemaining} seconds...";
            }
            if (btnNewOrder != null)
            {
                btnNewOrder.Text = $"🔄  START NEW ORDER NOW ({_secondsRemaining}s)";
            }

            if (_secondsRemaining <= 0)
            {
                timerCountdown?.Stop();
                timerCountdown?.Dispose();
                BtnNewOrder_Click(this, EventArgs.Empty);
            }
        }

        // ── Button Events ────────────────────────────────────────────────
        private void BtnNewOrder_Click(object sender, EventArgs e)
        {
            timerCountdown?.Stop();
            timerCountdown?.Dispose();

            KioskSession.StartNewOrder();

            var welcome = Application.OpenForms.OfType<Form1>().FirstOrDefault();
            welcome?.Show();

            var formsToClose = Application.OpenForms
                .Cast<Form>()
                .Where(f => f is not Form1)
                .ToList();

            foreach (var f in formsToClose)
                f.Close();
        }
    }
}
