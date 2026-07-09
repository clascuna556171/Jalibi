using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using JollibeeKiosk.Services;
using JollibeeKiosk.Models;

namespace JollibeeKiosk
{
    /// <summary>
    /// Screen 4 — Checkout: shows cart contents, subtotal, 12% VAT breakdown,
    /// a dynamic Peach Mango Pie upsell panel, and delete functions.
    /// </summary>
    public partial class FormCheckout : Form
    {
        private readonly Form _opener;

        // Custom UI items
        private Panel? panelUpsell;
        private Label? lblUpsellTitle;
        private Button? btnAddUpsell;
        private Button? btnRemoveItem;
        private Label? lblVATInfo;

        public FormCheckout(Form opener)
        {
            _opener = opener;
            InitializeComponent();
            SetupModernUI();
        }

        // ── Custom Setup ─────────────────────────────────────────────────
        private void SetupModernUI()
        {
            this.BackColor = UIStyle.LightBg;

            // 1. Header Style
            panelCOHeader.BackColor = Color.White;
            lblCOTitle.Text = "Review Your Order";
            lblCOTitle.Font = UIStyle.GetHeaderFont(22f);
            lblCOTitle.ForeColor = UIStyle.DarkText;

            panelCOHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, 0, panelCOHeader.Height - 1, panelCOHeader.Width, panelCOHeader.Height - 1);
            };

            // 2. Adjust ListView Dock and Size
            lvwCart.Dock = DockStyle.None;
            lvwCart.Location = new Point(20, 100);
            lvwCart.Size = new Size(960, 340);
            lvwCart.BorderStyle = BorderStyle.None;
            lvwCart.GridLines = false;
            lvwCart.FullRowSelect = true;
            lvwCart.Columns[0].Width = 580; // Expand Item Name column to fill empty space

            // Custom borders for ListView container
            this.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawRectangle(pen, lvwCart.Left - 1, lvwCart.Top - 1, lvwCart.Width + 2, lvwCart.Height + 2);
            };

            // 3. Create Upsell Banner
            panelUpsell = new Panel
            {
                Location = new Point(20, 460),
                Size = new Size(960, 90),
                BackColor = Color.FromArgb(255, 251, 230), // soft warm yellow tint
            };
            panelUpsell.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.YellowAccent, 2);
                e.Graphics.DrawRectangle(pen, 0, 0, panelUpsell.Width - 1, panelUpsell.Height - 1);
            };
            UIStyle.ApplyRoundedCorners(panelUpsell, 16);

            var lblUpsellIcon = new Label
            {
                Text = "🥧",
                Font = new Font("Segoe UI Emoji", 28f),
                Location = new Point(20, 15),
                Size = new Size(60, 60),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            lblUpsellTitle = new Label
            {
                Text = "Complete your meal! Add a hot Peach Mango Pie for only ₱49.00?",
                Font = UIStyle.GetBodyFont(12f, FontStyle.Bold),
                ForeColor = UIStyle.YellowDark,
                Location = new Point(90, 20),
                Size = new Size(600, 50),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };

            btnAddUpsell = new Button
            {
                Text = "➕ Add to Order",
                Font = UIStyle.GetBodyFont(11f, FontStyle.Bold),
                BackColor = UIStyle.RedPrimary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(180, 40),
                Location = new Point(750, 25),
                Cursor = Cursors.Hand
            };
            btnAddUpsell.FlatAppearance.BorderSize = 0;
            UIStyle.ApplyRoundedCorners(btnAddUpsell, 20);
            
            btnAddUpsell.Click += BtnAddUpsell_Click;

            panelUpsell.Controls.Add(lblUpsellIcon);
            panelUpsell.Controls.Add(lblUpsellTitle);
            panelUpsell.Controls.Add(btnAddUpsell);
            this.Controls.Add(panelUpsell);

            // 4. Footer Style
            panelCOFooter.BackColor = Color.White;
            panelCOFooter.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, 0, 0, panelCOFooter.Width, 0);
            };

            lblCOSubtotal.Font = UIStyle.GetBodyFont(14f, FontStyle.Bold);
            lblCOSubtotal.ForeColor = UIStyle.DarkText;
            lblCOSubtotal.Location = new Point(20, 15);
            lblCOSubtotal.Size = new Size(300, 25);

            lblVATInfo = new Label
            {
                Text = "Includes 12% VAT",
                Font = UIStyle.GetSmallFont(9f),
                ForeColor = UIStyle.MutedText,
                Location = new Point(20, 42),
                Size = new Size(300, 20)
            };
            panelCOFooter.Controls.Add(lblVATInfo);

            // Remove Selected Button
            btnRemoveItem = new Button
            {
                Text = "🗑️ Remove Item",
                Font = UIStyle.GetBodyFont(11f, FontStyle.Bold),
                ForeColor = UIStyle.RedPrimary,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(160, 44),
                Location = new Point(340, 20),
                Cursor = Cursors.Hand
            };
            btnRemoveItem.FlatAppearance.BorderSize = 1;
            btnRemoveItem.FlatAppearance.BorderColor = UIStyle.RedPrimary;
            UIStyle.ApplyRoundedCorners(btnRemoveItem, 22);
            btnRemoveItem.Click += BtnRemoveItem_Click;
            panelCOFooter.Controls.Add(btnRemoveItem);

            // Back Button
            btnBack.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            btnBack.ForeColor = UIStyle.MutedText;
            btnBack.BackColor = Color.White;
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 1;
            btnBack.FlatAppearance.BorderColor = UIStyle.BorderColor;
            btnBack.Size = new Size(120, 44);
            btnBack.Location = new Point(520, 20);
            UIStyle.ApplyRoundedCorners(btnBack, 22);

            // Proceed to payment Button
            btnApplyDiscount.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            btnApplyDiscount.BackColor = UIStyle.GreenSuccess;
            btnApplyDiscount.ForeColor = Color.White;
            btnApplyDiscount.FlatStyle = FlatStyle.Flat;
            btnApplyDiscount.FlatAppearance.BorderSize = 0;
            btnApplyDiscount.Text = "PROCEED TO PAYMENT →";
            btnApplyDiscount.Size = new Size(280, 44);
            btnApplyDiscount.Location = new Point(660, 20);
            UIStyle.ApplyRoundedCorners(btnApplyDiscount, 22);
        }

        // ── Form Load ────────────────────────────────────────────────────
        private void FormCheckout_Load(object sender, EventArgs e)
        {
            LoadCartIntoListView();
        }

        // ── Screen Loading ────────────────────────────────────────────────
        private void LoadCartIntoListView()
        {
            lvwCart.Items.Clear();

            foreach (OrderItem oi in KioskSession.CurrentOrder.Items)
            {
                var row = new ListViewItem(oi.Item.Name);
                row.SubItems.Add($"₱{oi.Item.Price:F2}");
                row.SubItems.Add(oi.Quantity.ToString());
                row.SubItems.Add($"₱{oi.LineTotal:F2}");

                lvwCart.Items.Add(row);
            }

            decimal subtotal = KioskSession.CurrentOrder.CalculateSubtotal();
            decimal vatIncluded = subtotal * 0.12m; // 12% VAT included Philippines
            
            lblCOSubtotal.Text = $"Subtotal:   ₱{subtotal:F2}";
            if (lblVATInfo != null)
            {
                lblVATInfo.Text = $"12% VAT Included: ₱{vatIncluded:F2}";
            }

            btnApplyDiscount.Enabled = KioskSession.CurrentOrder.Items.Count > 0;
            if (KioskSession.CurrentOrder.Items.Count == 0)
            {
                btnApplyDiscount.BackColor = Color.LightGray;
            }
            else
            {
                btnApplyDiscount.BackColor = UIStyle.GreenSuccess;
            }
        }

        // ── Button / Upsell Events ────────────────────────────────────────
        private void BtnAddUpsell_Click(object? sender, EventArgs e)
        {
            // Find Peach Mango Pie (ID 11) in repository
            var pie = MenuRepository.GetById(11);
            if (pie != null)
            {
                KioskSession.CurrentOrder.AddItem(pie, 1);
                LoadCartIntoListView();
                
                if (lblUpsellTitle != null) lblUpsellTitle.Text = "Added Peach Mango Pie to your order! 😋";
                if (btnAddUpsell != null) btnAddUpsell.Enabled = false;
                if (panelUpsell != null) panelUpsell.BackColor = Color.FromArgb(240, 248, 240); // Soft green
            }
        }

        private void BtnRemoveItem_Click(object? sender, EventArgs e)
        {
            if (lvwCart.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select an item from the list to remove.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int selectedIdx = lvwCart.SelectedIndices[0];
            var selectedItem = KioskSession.CurrentOrder.Items[selectedIdx];
            
            KioskSession.CurrentOrder.Items.Remove(selectedItem);
            
            // Re-enable upsell pie if it was removed
            if (selectedItem.Item.Id == 11)
            {
                if (lblUpsellTitle != null) lblUpsellTitle.Text = "Complete your meal! Add a hot Peach Mango Pie for only ₱49.00?";
                if (btnAddUpsell != null) btnAddUpsell.Enabled = true;
                if (panelUpsell != null) panelUpsell.BackColor = Color.FromArgb(255, 251, 230);
            }
            
            LoadCartIntoListView();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            _opener.Show();
            this.Close();
        }

        private void BtnApplyDiscount_Click(object sender, EventArgs e)
        {
            new FormDiscount(this).Show();
            this.Hide();
        }
    }
}

