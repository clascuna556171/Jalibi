using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using JollibeeKiosk.Models;
using JollibeeKiosk.Services;

namespace JollibeeKiosk
{
    public partial class FormCustomization : Form
    {
        private readonly MenuItem _baseItem;
        public int SelectedQuantity { get; private set; } = 1;

        // Customization selections
        private string _selectedPart = "Thigh";
        private string _selectedSpice = "Original";
        private decimal _addOnCost = 0m;

        // Track controls to read options
        private readonly List<RadioButton> _partRadios = new();
        private readonly List<RadioButton> _spiceRadios = new();
        private readonly List<CheckBox> _addonChecks = new();

        public FormCustomization(MenuItem item)
        {
            _baseItem = item;
            InitializeComponent();
            SetupModalDesign();
            BuildDynamicModifiers();
            UpdatePriceLabel();
        }

        private void SetupModalDesign()
        {
            this.BackColor = Color.White;

            // Categories and names
            lblItemCategory.Text = _baseItem.Category.ToUpper();
            lblItemCategory.Font = UIStyle.GetSmallFont(10f, FontStyle.Bold);
            lblItemCategory.ForeColor = UIStyle.RedPrimary;

            lblItemName.Text = _baseItem.Name;
            lblItemName.Font = UIStyle.GetHeaderFont(18f);
            lblItemName.ForeColor = UIStyle.DarkText;

            lblEmojiVisual.Text = GetFoodEmoji(_baseItem);
            lblEmojiVisual.BackColor = Color.FromArgb(250, 250, 252);
            UIStyle.ApplyRoundedCorners(lblEmojiVisual, 16);

            // Footer Panel Style
            panelFooter.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, 0, 0, panelFooter.Width, 0);
            };

            btnCancel.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            btnCancel.ForeColor = UIStyle.MutedText;
            btnCancel.BackColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 1;
            btnCancel.FlatAppearance.BorderColor = UIStyle.BorderColor;
            UIStyle.ApplyRoundedCorners(btnCancel, 20);

            btnAddToOrder.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            btnAddToOrder.BackColor = UIStyle.RedPrimary;
            btnAddToOrder.ForeColor = Color.White;
            btnAddToOrder.FlatStyle = FlatStyle.Flat;
            btnAddToOrder.FlatAppearance.BorderSize = 0;
            UIStyle.ApplyRoundedCorners(btnAddToOrder, 20);

            btnMinus.BackColor = Color.White;
            btnMinus.ForeColor = UIStyle.DarkText;
            btnMinus.FlatStyle = FlatStyle.Flat;
            btnMinus.FlatAppearance.BorderColor = UIStyle.BorderColor;
            UIStyle.ApplyRoundedCorners(btnMinus, btnMinus.Height / 2);

            btnPlus.BackColor = Color.White;
            btnPlus.ForeColor = UIStyle.DarkText;
            btnPlus.FlatStyle = FlatStyle.Flat;
            btnPlus.FlatAppearance.BorderColor = UIStyle.BorderColor;
            UIStyle.ApplyRoundedCorners(btnPlus, btnPlus.Height / 2);

            lblQtyVal.Font = UIStyle.GetHeaderFont(14f);
        }

        private void BuildDynamicModifiers()
        {
            flpModifiers.Controls.Clear();
            flpModifiers.FlowDirection = FlowDirection.TopDown;
            flpModifiers.WrapContents = false;
            flpModifiers.Padding = new Padding(5);

            string cat = _baseItem.Category.ToLower();

            // 1. Choose Part (Chicken only)
            if (cat.Contains("chicken"))
            {
                var gpPart = CreateModifierGroup("Choose your part:");
                var parts = new[] { "Thigh", "Breast", "Leg", "Wing" };
                foreach (var p in parts)
                {
                    var r = CreateRadioButton(p, p == "Thigh");
                    r.CheckedChanged += (s, e) => { if (r.Checked) _selectedPart = p; };
                    _partRadios.Add(r);
                    gpPart.Controls.Add(r);
                }
                flpModifiers.Controls.Add(gpPart);
            }

            // 2. Spicy or Original (Chicken / Burgers)
            if (cat.Contains("chicken") || cat.Contains("burger"))
            {
                var gpSpice = CreateModifierGroup("Spicy or Original?");
                var spices = new[] { "Original", "Spicy" };
                foreach (var sp in spices)
                {
                    var r = CreateRadioButton(sp, sp == "Original");
                    r.CheckedChanged += (s, e) => { if (r.Checked) _selectedSpice = sp; };
                    _spiceRadios.Add(r);
                    gpSpice.Controls.Add(r);
                }
                flpModifiers.Controls.Add(gpSpice);
            }

            // 3. Add-ons (General)
            var gpAddons = CreateModifierGroup("Add-ons:");
            var addons = new List<(string Name, decimal Price)>();
            if (cat.Contains("chicken"))
            {
                addons.Add(("Extra Gravy", 15.00m));
                addons.Add(("Add Peach Mango Pie", 45.00m));
            }
            else if (cat.Contains("burger") || cat.Contains("pasta") || cat.Contains("rice"))
            {
                addons.Add(("Extra Cheese", 15.00m));
                addons.Add(("Upgrade to Fries & Drink", 35.00m));
            }
            else
            {
                addons.Add(("Extra Scoop / Size Upgrade", 15.00m));
            }

            foreach (var ad in addons)
            {
                var cb = CreateCheckBox($"{ad.Name} (+₱{ad.Price:F2})", ad.Price);
                cb.CheckedChanged += (s, e) =>
                {
                    RecalculateAddonCost();
                    UpdatePriceLabel();
                };
                _addonChecks.Add(cb);
                gpAddons.Controls.Add(cb);
            }
            flpModifiers.Controls.Add(gpAddons);
        }

        // ── Modifier Layout Helpers ─────────────────────────────────────
        private GroupBox CreateModifierGroup(string title)
        {
            var gp = new GroupBox
            {
                Text = title,
                Width = 430,
                Height = 110,
                Font = UIStyle.GetBodyFont(10.5f, FontStyle.Bold),
                ForeColor = UIStyle.RedPrimary,
                Margin = new Padding(0, 0, 0, 10),
                FlatStyle = FlatStyle.Flat
            };

            // Layout items horizontally inside the groupbox
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                Padding = new Padding(5, 10, 5, 5),
                WrapContents = true
            };
            gp.Controls.Add(flow);
            return gp;
        }

        private RadioButton CreateRadioButton(string text, bool checkedState)
        {
            return new RadioButton
            {
                Text = text,
                Checked = checkedState,
                Font = UIStyle.GetBodyFont(10f),
                ForeColor = UIStyle.DarkText,
                AutoSize = true,
                Margin = new Padding(10, 5, 20, 5),
                Cursor = Cursors.Hand
            };
        }

        private CheckBox CreateCheckBox(string text, decimal price)
        {
            return new CheckBox
            {
                Text = text,
                Tag = price,
                Font = UIStyle.GetBodyFont(10f),
                ForeColor = UIStyle.DarkText,
                AutoSize = true,
                Margin = new Padding(10, 5, 20, 5),
                Cursor = Cursors.Hand
            };
        }

        // ── Cost Updates ─────────────────────────────────────────────────
        private void RecalculateAddonCost()
        {
            _addOnCost = 0m;
            foreach (var cb in _addonChecks)
            {
                if (cb.Checked && cb.Tag is decimal price)
                {
                    _addOnCost += price;
                }
            }
        }

        private void UpdatePriceLabel()
        {
            decimal unitPrice = _baseItem.Price + _addOnCost;
            decimal totalCost = unitPrice * SelectedQuantity;
            btnAddToOrder.Text = $"Add to Order - ₱{totalCost:F2}";
        }

        // ── Quantity adjustments ─────────────────────────────────────────
        private void BtnMinus_Click(object sender, EventArgs e)
        {
            if (SelectedQuantity > 1)
            {
                SelectedQuantity--;
                lblQtyVal.Text = SelectedQuantity.ToString();
                UpdatePriceLabel();
            }
        }

        private void BtnPlus_Click(object sender, EventArgs e)
        {
            SelectedQuantity++;
            lblQtyVal.Text = SelectedQuantity.ToString();
            UpdatePriceLabel();
        }

        // ── Final Actions ────────────────────────────────────────────────
        private void BtnAddToOrder_Click(object sender, EventArgs e)
        {
            // Build the customized title
            var details = new List<string>();
            string cat = _baseItem.Category.ToLower();

            if (cat.Contains("chicken"))
            {
                details.Add(_selectedPart);
                details.Add(_selectedSpice);
            }
            else if (cat.Contains("burger"))
            {
                details.Add(_selectedSpice);
            }

            foreach (var cb in _addonChecks)
            {
                if (cb.Checked)
                {
                    // Extract name before visual brace
                    string addonName = cb.Text.Split('(')[0].Trim();
                    details.Add(addonName);
                }
            }

            // Modify the base item detail safely so it gets logged specifically in the receipt
            string customName = _baseItem.Name;
            if (details.Count > 0)
            {
                customName += " (" + string.Join(", ", details) + ")";
            }

            // Create customized item
            var customizedItem = new MenuItem
            {
                Id = _baseItem.Id,
                Name = customName,
                Price = _baseItem.Price + _addOnCost,
                Category = _baseItem.Category
            };

            // Set session order (Member 2 AddItem takes MenuItem)
            KioskSession.CurrentOrder.AddItem(customizedItem, SelectedQuantity);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // ── Asset helpers ────────────────────────────────────────────────
        private static string GetFoodEmoji(MenuItem item)
        {
            string name = item.Name.ToLower();
            if (name.Contains("chicken")) return "🍗";
            if (name.Contains("spaghetti")) return "🍝";
            if (name.Contains("burger")) return "🍔";
            if (name.Contains("hotdog")) return "🌭";
            if (name.Contains("pie")) return "🥧";
            if (name.Contains("sundae")) return "🍨";
            if (name.Contains("fries")) return "🍟";
            if (name.Contains("juice") || name.Contains("coke") || name.Contains("drink")) return "🥤";
            if (name.Contains("steak")) return "🍛";
            return "🍔";
        }
    }
}
