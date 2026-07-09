using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using JollibeeKiosk.Services;
using JollibeeKiosk.Models;

namespace JollibeeKiosk
{
    /// <summary>
    /// Screen 3 — Displays the full Jollibee menu with a category sidebar,
    /// dynamic food cards (emojis, calories), and popup customization modal triggers.
    /// </summary>
    public partial class FormMenu : Form
    {
        // ── Fields ───────────────────────────────────────────────────────
        private readonly Form _opener;
        private readonly Dictionary<int, int> _uiQuantities = new();

        // Category Sidebar
        private FlowLayoutPanel? panelCategories;
        private readonly List<Button> _categoryButtons = new();
        private string _activeCategory = "All";

        // ── Constructor ──────────────────────────────────────────────────
        public FormMenu(Form opener)
        {
            _opener = opener;
            InitializeComponent();
            SetupModernUI();
        }

        // ── Custom Setup ─────────────────────────────────────────────────
        private void SetupModernUI()
        {
            this.BackColor = UIStyle.LightBg;

            // 1. Style Header
            panelMenuHeader.BackColor = Color.White;
            lblMenuTitle.Font = UIStyle.GetHeaderFont(22f);
            lblMenuTitle.ForeColor = UIStyle.DarkText;

            // Header bottom border
            panelMenuHeader.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, 0, panelMenuHeader.Height - 1, panelMenuHeader.Width, panelMenuHeader.Height - 1);
            };

            // Order Type Badge Style
            lblMenuOrderType.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            lblMenuOrderType.ForeColor = UIStyle.RedPrimary;
            lblMenuOrderType.BackColor = Color.FromArgb(254, 242, 242); // Soft red
            lblMenuOrderType.TextAlign = ContentAlignment.MiddleCenter;
            lblMenuOrderType.Cursor = Cursors.Hand;
            UIStyle.ApplyRoundedCorners(lblMenuOrderType, 12);
            
            lblMenuOrderType.Click += (s, e) =>
            {
                KioskSession.CurrentOrder.OrderType = KioskSession.CurrentOrder.OrderType == OrderType.DineIn 
                    ? OrderType.TakeOut 
                    : OrderType.DineIn;
                UpdateOrderTypeBadge();
            };

            // 2. Style Footer
            panelMenuFooter.BackColor = Color.White;
            lblCartInfo.Font = UIStyle.GetBodyFont(13.5f, FontStyle.Bold);
            lblCartInfo.ForeColor = UIStyle.DarkText;

            // Footer top border
            panelMenuFooter.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, 0, 0, panelMenuFooter.Width, 0);
            };

            btnMenuBack.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            btnMenuBack.ForeColor = UIStyle.MutedText;
            btnMenuBack.BackColor = Color.White;
            btnMenuBack.FlatStyle = FlatStyle.Flat;
            btnMenuBack.FlatAppearance.BorderSize = 1;
            btnMenuBack.FlatAppearance.BorderColor = UIStyle.BorderColor;
            btnMenuBack.Size = new Size(130, 44);
            UIStyle.ApplyRoundedCorners(btnMenuBack, 22);

            btnViewCart.Font = UIStyle.GetBodyFont(11f, FontStyle.Bold);
            btnViewCart.BackColor = UIStyle.RedPrimary;
            btnViewCart.ForeColor = Color.White;
            btnViewCart.FlatStyle = FlatStyle.Flat;
            btnViewCart.FlatAppearance.BorderSize = 0;
            btnViewCart.Size = new Size(160, 44);
            UIStyle.ApplyRoundedCorners(btnViewCart, 22);

            // 3. Create Category Panel
            panelCategories = new FlowLayoutPanel
            {
                Width = 200,
                Dock = DockStyle.Left,
                BackColor = Color.White,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(0, 10, 0, 0)
            };

            // Category right border
            panelCategories.Paint += (s, e) =>
            {
                using var pen = new Pen(UIStyle.BorderColor, 2);
                e.Graphics.DrawLine(pen, panelCategories.Width - 1, 0, panelCategories.Width - 1, panelCategories.Height);
            };

            var categories = new[] { "All", "Chicken", "Burgers", "Pasta", "Hotdog", "Sides", "Drinks", "Desserts", "Rice Meals" };
            foreach (var cat in categories)
            {
                var btnCat = new Button
                {
                    Text = cat,
                    Padding = new Padding(30, 0, 0, 0),
                    Tag = cat,
                    Size = new Size(198, 55),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = UIStyle.DarkText,
                    Font = UIStyle.GetBodyFont(11f, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Cursor = Cursors.Hand
                };
                btnCat.FlatAppearance.BorderSize = 0;
                btnCat.FlatAppearance.MouseOverBackColor = Color.FromArgb(250, 250, 250);
                btnCat.FlatAppearance.MouseDownBackColor = Color.FromArgb(240, 240, 240);

                // Custom paint active category bar
                btnCat.Paint += (s, e) =>
                {
                    if (s is Button b && b.Tag?.ToString() == _activeCategory)
                    {
                        using var brush = new SolidBrush(UIStyle.RedPrimary);
                        e.Graphics.FillRectangle(brush, 0, 0, 6, b.Height);
                    }
                };

                btnCat.Click += (s, e) =>
                {
                    if (s is Button b)
                    {
                        _activeCategory = b.Tag?.ToString() ?? "All";
                        UpdateCategoryButtonStyles();
                        FilterMenuCards();
                    }
                };

                _categoryButtons.Add(btnCat);
                panelCategories.Controls.Add(btnCat);
            }

            // Docking adjustment
            this.Controls.Add(panelCategories);
            panelCategories.SendToBack(); // Let Left dock take its space first
            flpMenuItems.BringToFront();  // Let Fill dock take remaining space

            UpdateCategoryButtonStyles();
        }

        private void UpdateCategoryButtonStyles()
        {
            foreach (var btn in _categoryButtons)
            {
                bool isActive = btn.Tag?.ToString() == _activeCategory;
                btn.ForeColor = isActive ? UIStyle.RedPrimary : UIStyle.DarkText;
                btn.BackColor = isActive ? Color.FromArgb(254, 242, 242) : Color.White;
                btn.Invalidate();
            }
        }

        private void FilterMenuCards()
        {
            foreach (Control card in flpMenuItems.Controls)
            {
                if (card.Tag is int itemId)
                {
                    var item = MenuRepository.GetById(itemId);
                    if (item != null)
                    {
                        bool visible = _activeCategory == "All" || item.Category.Equals(_activeCategory, StringComparison.OrdinalIgnoreCase);
                        card.Visible = visible;
                    }
                }
            }
        }

        private void UpdateOrderTypeBadge()
        {
            lblMenuOrderType.Text = KioskSession.CurrentOrder.OrderType == OrderType.DineIn
                ? "🍽️  Dine In (Toggle)"
                : "🥡  Take Out (Toggle)";
        }

        // ── Form Load ────────────────────────────────────────────────────
        private void FormMenu_Load(object sender, EventArgs e)
        {
            // Sync with current order quantities in session
            _uiQuantities.Clear();
            foreach (var oi in KioskSession.CurrentOrder.Items)
            {
                _uiQuantities[oi.Item.Id] = oi.Quantity;
            }

            UpdateOrderTypeBadge();
            LoadMenuCards();
            FilterMenuCards();
        }

        // ── Screen Loading ────────────────────────────────────────────────
        private void LoadMenuCards()
        {
            flpMenuItems.Controls.Clear();
            List<MenuItem> allItems = MenuRepository.GetAll();

            foreach (MenuItem item in allItems)
            {
                Panel card = CreateMenuItemCard(item);
                flpMenuItems.Controls.Add(card);
            }

            RefreshCartFooter();
        }

        // ── Helper for beautiful pastel colors ───────────────────────────
        private Color GetPastelColor(string name)
        {
            int hash = name.GetHashCode();
            int r = (hash & 0xFF0000) >> 16;
            int g = (hash & 0x00FF00) >> 8;
            int b = hash & 0x0000FF;
            return Color.FromArgb((r + 255) / 2, (g + 255) / 2, (b + 255) / 2);
        }

        // ── Card Builder ─────────────────────────────────────────────────
        private Panel CreateMenuItemCard(MenuItem item)
        {
            const int CardWidth  = 240;
            const int CardHeight = 280;

            var card = new Panel
            {
                Size      = new Size(CardWidth, CardHeight),
                BackColor = Color.White,
                Margin    = new Padding(12),
                Tag       = item.Id
            };

            card.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(235, 235, 240), 2);
                e.Graphics.DrawRectangle(pen, 1, 1, CardWidth - 2, CardHeight - 2);
            };

            // ── Top Visual Panel ─────────────────────────────────────────
            var topPanel = new Panel
            {
                Size = new Size(CardWidth - 4, 130),
                Location = new Point(2, 2),
                BackColor = Color.FromArgb(250, 250, 252)
            };

            string[] words = item.Name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string initials = string.Join("", words.Select(w => w[0])).ToUpper();
            if (initials.Length > 2) initials = initials.Substring(0, 2);

            var pnlImage = new Panel
            {
                Size = new Size(90, 90),
                Location = new Point((CardWidth - 90) / 2, 25),
                BackColor = GetPastelColor(item.Name),
                Cursor = Cursors.Hand,
                BackgroundImage = GetFoodIcon(item),
                BackgroundImageLayout = ImageLayout.Center
            };
            UIStyle.ApplyRoundedCorners(pnlImage, 45);

            var lblCalories = new Label
            {
                Text = $"🔥 {GetCalorieInfo(item)} Cal",
                Font = UIStyle.GetSmallFont(8.5f, FontStyle.Bold),
                ForeColor = UIStyle.MutedText,
                AutoSize = true,
                Location = new Point(10, 10),
                BackColor = Color.Transparent
            };

            topPanel.Controls.Add(lblCalories);
            topPanel.Controls.Add(pnlImage);

            // ── Item Name ────────────────────────────────────────────────
            var lblName = new Label
            {
                Text      = item.Name,
                Font      = UIStyle.GetBodyFont(10.5f, FontStyle.Bold),
                ForeColor = UIStyle.DarkText,
                AutoSize  = false,
                Size      = new Size(CardWidth - 20, 42),
                Location  = new Point(10, 140),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor    = Cursors.Hand
            };

            // ── Price ────────────────────────────────────────────────────
            var lblPrice = new Label
            {
                Text      = $"₱{item.Price:F2}",
                Font      = UIStyle.GetSubHeaderFont(13f),
                ForeColor = UIStyle.RedPrimary,
                AutoSize  = false,
                Size      = new Size(CardWidth, 25),
                Location  = new Point(0, 185),
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor    = Cursors.Hand
            };

            // ── Quantity Section ─────────────────────────────────────────
            int currentQty = _uiQuantities.GetValueOrDefault(item.Id, 0);

            var qtyPanel = new Panel
            {
                Size = new Size(CardWidth, 45),
                Location = new Point(0, 220)
            };

            var lblQty = new Label
            {
                Name      = $"lblQty_{item.Id}",
                Text      = currentQty.ToString(),
                Font      = UIStyle.GetSubHeaderFont(13f),
                ForeColor = UIStyle.DarkText,
                AutoSize  = false,
                Size      = new Size(70, 35),
                Location  = new Point(85, 5),
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Minus Button (−)
            var btnMinus = new Button
            {
                Text      = "−",
                Font      = UIStyle.GetSubHeaderFont(13f),
                BackColor = UIStyle.RedPrimary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size      = new Size(35, 35),
                Location  = new Point(45, 5),
                Cursor    = Cursors.Hand
            };
            btnMinus.FlatAppearance.BorderSize = 0;
            UIStyle.ApplyRoundedCorners(btnMinus, 17);

            btnMinus.Click += (_, _) =>
            {
                if (_uiQuantities.GetValueOrDefault(item.Id, 0) <= 0) return;

                _uiQuantities[item.Id]--;
                KioskSession.CurrentOrder.RemoveItem(item.Id);
                lblQty.Text = _uiQuantities[item.Id].ToString();
                RefreshCartFooter();
            };

            // Plus Button (+)
            var btnPlus = new Button
            {
                Text      = "+",
                Font      = UIStyle.GetSubHeaderFont(13f),
                BackColor = UIStyle.RedPrimary,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Size      = new Size(35, 35),
                Location  = new Point(160, 5),
                Cursor    = Cursors.Hand
            };
            btnPlus.FlatAppearance.BorderSize = 0;
            UIStyle.ApplyRoundedCorners(btnPlus, 17);

            btnPlus.Click += (_, _) =>
            {
                _uiQuantities.TryAdd(item.Id, 0);
                _uiQuantities[item.Id]++;
                KioskSession.CurrentOrder.AddItem(item, 1);
                lblQty.Text = _uiQuantities[item.Id].ToString();
                RefreshCartFooter();
            };

            qtyPanel.Controls.Add(btnMinus);
            qtyPanel.Controls.Add(lblQty);
            qtyPanel.Controls.Add(btnPlus);

            // Assemble
            card.Controls.Add(topPanel);
            card.Controls.Add(lblName);
            card.Controls.Add(lblPrice);
            card.Controls.Add(qtyPanel);

            // Body clicks open customization dialog
            card.Click += CardBody_Click;
            topPanel.Click += CardBody_Click;
            pnlImage.Click += CardBody_Click;
            lblName.Click += CardBody_Click;
            lblPrice.Click += CardBody_Click;

            UIStyle.ApplyRoundedCorners(card, 16);

            return card;
        }

        // ── Card Click Handler (Open Customization Modal) ───────────────
        private void CardBody_Click(object? sender, EventArgs e)
        {
            Control? ctrl = sender as Control;
            int itemId = 0;
            while (ctrl != null)
            {
                if (ctrl.Tag is int id)
                {
                    itemId = id;
                    break;
                }
                ctrl = ctrl.Parent;
            }

            if (itemId == 0) return;

            MenuItem? item = MenuRepository.GetById(itemId);
            if (item == null) return;

            // Open customization dialog
            using var modal = new FormCustomization(item);
            if (modal.ShowDialog(this) == DialogResult.OK)
            {
                int quantity = modal.SelectedQuantity;
                if (quantity > 0)
                {
                    _uiQuantities.TryAdd(item.Id, 0);
                    _uiQuantities[item.Id] += quantity;
                    
                    // Add details to order
                    KioskSession.CurrentOrder.AddItem(item, quantity);

                    // Refresh specific label
                    var qtyLabel = this.Controls.Find($"lblQty_{item.Id}", true).FirstOrDefault() as Label;
                    if (qtyLabel != null)
                    {
                        qtyLabel.Text = _uiQuantities[item.Id].ToString();
                    }
                    RefreshCartFooter();
                }
            }
        }

        // ── Programmatic Icon Vector Drawing Helper ──────────────────────
        private Image GetFoodIcon(MenuItem item)
        {
            Bitmap bmp = new Bitmap(90, 90);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                string name = item.Name.ToLower();
                string category = item.Category.ToLower();

                if (name.Contains("chicken") || category.Contains("chicken"))
                {
                    // Draw drumstick bone
                    g.FillEllipse(Brushes.White, 20, 60, 12, 12);
                    g.FillEllipse(Brushes.White, 28, 62, 12, 12);
                    using (Pen bonePen = new Pen(Color.White, 8))
                    {
                        g.DrawLine(bonePen, 30, 60, 45, 45);
                    }
                    // Golden brown meat
                    using (var brush = new SolidBrush(Color.FromArgb(205, 133, 63)))
                    {
                        g.FillEllipse(brush, 35, 20, 40, 35);
                    }
                }
                else if (name.Contains("spaghetti") || category.Contains("pasta"))
                {
                    // Plate
                    g.FillEllipse(Brushes.White, 10, 10, 70, 70);
                    g.DrawEllipse(Pens.LightGray, 10, 10, 70, 70);
                    // Golden noodles
                    using (var noodlePen = new Pen(Color.FromArgb(255, 215, 0), 4))
                    {
                        g.DrawArc(noodlePen, 25, 25, 40, 40, 0, 180);
                        g.DrawArc(noodlePen, 20, 30, 45, 30, 45, 180);
                        g.DrawArc(noodlePen, 22, 22, 40, 40, 90, 180);
                    }
                    // Red sauce
                    g.FillEllipse(Brushes.Red, 35, 35, 20, 20);
                }
                else if (name.Contains("burger") || category.Contains("burger"))
                {
                    // Bottom bun
                    using (var bunBrush = new SolidBrush(Color.FromArgb(222, 184, 135)))
                    {
                        g.FillEllipse(bunBrush, 15, 50, 60, 20);
                    }
                    // Patty
                    using (var pattyBrush = new SolidBrush(Color.FromArgb(139, 69, 19)))
                    {
                        g.FillRectangle(pattyBrush, 15, 43, 60, 10);
                    }
                    // Cheese
                    g.FillPolygon(Brushes.Gold, new Point[] {
                        new Point(12, 43), new Point(78, 43), new Point(45, 50)
                    });
                    // Top bun
                    using (var bunBrush = new SolidBrush(Color.FromArgb(222, 184, 135)))
                    {
                        g.FillPie(bunBrush, 15, 20, 60, 40, 180, 180);
                    }
                }
                else if (name.Contains("hotdog") || category.Contains("hotdog"))
                {
                    // Bun
                    using (var bunBrush = new SolidBrush(Color.FromArgb(222, 184, 135)))
                    {
                        g.FillEllipse(bunBrush, 15, 30, 60, 30);
                    }
                    // Sausage
                    using (var sausageBrush = new SolidBrush(Color.FromArgb(178, 34, 34)))
                    {
                        g.FillRectangle(sausageBrush, 10, 40, 70, 12);
                        g.FillEllipse(sausageBrush, 5, 40, 12, 12);
                        g.FillEllipse(sausageBrush, 73, 40, 12, 12);
                    }
                    // Mustard
                    using (var mustardPen = new Pen(Color.Gold, 2))
                    {
                        g.DrawArc(mustardPen, 15, 38, 15, 12, 0, 180);
                        g.DrawArc(mustardPen, 35, 38, 15, 12, 0, 180);
                        g.DrawArc(mustardPen, 55, 38, 15, 12, 0, 180);
                    }
                }
                else if (name.Contains("fries") || category.Contains("sides"))
                {
                    // Red Box
                    g.FillPolygon(Brushes.Red, new Point[] {
                        new Point(25, 40), new Point(65, 40), new Point(60, 80), new Point(30, 80)
                    });
                    // Golden Fries
                    using (var friesPen = new Pen(Color.Gold, 4))
                    {
                        g.DrawLine(friesPen, 30, 45, 20, 15);
                        g.DrawLine(friesPen, 38, 45, 30, 10);
                        g.DrawLine(friesPen, 45, 45, 45, 12);
                        g.DrawLine(friesPen, 52, 45, 60, 10);
                        g.DrawLine(friesPen, 60, 45, 70, 15);
                    }
                    // Smiling logo print
                    using (var smilePen = new Pen(Color.Gold, 3))
                    {
                        g.DrawArc(smilePen, 35, 50, 20, 15, 0, 180);
                    }
                }
                else if (name.Contains("pie") || name.Contains("sundae") || category.Contains("dessert"))
                {
                    if (name.Contains("pie"))
                    {
                        // Golden brown pie crust
                        using (var pieBrush = new SolidBrush(Color.FromArgb(244, 164, 96)))
                        {
                            g.FillRectangle(pieBrush, 15, 30, 60, 30);
                            g.FillEllipse(pieBrush, 10, 30, 10, 30);
                            g.FillEllipse(pieBrush, 70, 30, 10, 30);
                        }
                        // Flaky lines
                        using (var crustPen = new Pen(Color.FromArgb(210, 105, 30), 2))
                        {
                            g.DrawLine(crustPen, 25, 30, 25, 60);
                            g.DrawLine(crustPen, 40, 30, 40, 60);
                            g.DrawLine(crustPen, 55, 30, 55, 60);
                        }
                    }
                    else // Sundae
                    {
                        // Glass cup
                        g.FillPolygon(new SolidBrush(Color.FromArgb(200, 240, 255)), new Point[] {
                            new Point(25, 40), new Point(65, 40), new Point(55, 80), new Point(35, 80)
                        });
                        // Swirly whipped cream
                        g.FillEllipse(Brushes.White, 30, 20, 30, 30);
                        g.FillEllipse(Brushes.White, 35, 10, 20, 20);
                        // Red cherry/syrup top
                        g.FillEllipse(Brushes.Crimson, 40, 8, 10, 10);
                    }
                }
                else if (name.Contains("juice") || name.Contains("coke") || name.Contains("cola") || category.Contains("drinks"))
                {
                    // Cup
                    Brush cupBrush = name.Contains("juice") ? Brushes.Orange : Brushes.Red;
                    g.FillPolygon(cupBrush, new Point[] {
                        new Point(25, 30), new Point(65, 30), new Point(58, 80), new Point(32, 80)
                    });
                    // White Lid
                    g.FillEllipse(Brushes.White, 22, 25, 46, 10);
                    // Straw
                    using (var strawPen = new Pen(Color.White, 5))
                    {
                        g.DrawLine(strawPen, 45, 30, 55, 5);
                    }
                    using (var stripePen = new Pen(Color.Red, 2))
                    {
                        g.DrawLine(stripePen, 48, 22, 51, 14);
                    }
                }
                else // Default / Rice Meals
                {
                    // Rice bowl base
                    g.FillPie(Brushes.White, 15, 30, 60, 50, 0, 180);
                    g.DrawArc(Pens.Gray, 15, 30, 60, 50, 0, 180);
                    // Fluffy white rice
                    g.FillEllipse(Brushes.White, 25, 20, 40, 30);
                    // Brown gravy
                    using (var gravyBrush = new SolidBrush(Color.FromArgb(139, 69, 19)))
                    {
                        g.FillEllipse(gravyBrush, 35, 25, 20, 15);
                    }
                }
            }
            return bmp;
        }

        private static int GetCalorieInfo(MenuItem item)
        {
            string name = item.Name.ToLower();
            if (name.Contains("1 pc") || name.Contains("single")) return 320;
            if (name.Contains("2 pc") || name.Contains("double")) return 640;
            if (name.Contains("6 pc") || name.Contains("bucket")) return 1800;
            if (name.Contains("spaghetti")) return 450;
            if (name.Contains("yumburger")) return 350;
            if (name.Contains("hotdog")) return 390;
            if (name.Contains("fries")) return 280;
            if (name.Contains("pie")) return 250;
            if (name.Contains("sundae")) return 220;
            if (name.Contains("juice")) return 110;
            if (name.Contains("coke")) return 140;
            if (name.Contains("steak")) return 480;
            return 400;
        }

        // ── Footer Refresh ───────────────────────────────────────────────
        private void RefreshCartFooter()
        {
            int totalItems = _uiQuantities.Values.Sum();
            decimal subtotal = KioskSession.CurrentOrder.CalculateSubtotal();
            lblCartInfo.Text = $"🛒 {totalItems} item(s) in Cart  |  Total: ₱{subtotal:F2}";
        }

        // ── Button Events ────────────────────────────────────────────────
        private void BtnBack_Click(object sender, EventArgs e)
        {
            _opener.Show();
            this.Close();
        }

        private void BtnViewCart_Click(object sender, EventArgs e)
        {
            if (KioskSession.CurrentOrder.Items.Count == 0)
            {
                MessageBox.Show(
                    "Your cart is empty.\nPlease add at least one item before proceeding.",
                    "Empty Cart",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            new FormCheckout(this).Show();
            this.Hide();
        }
    }
}

