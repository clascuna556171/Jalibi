namespace JollibeeKiosk
{
    partial class FormCustomization
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblItemCategory = new System.Windows.Forms.Label();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblEmojiVisual = new System.Windows.Forms.Label();
            this.flpModifiers = new System.Windows.Forms.FlowLayoutPanel();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnAddToOrder = new System.Windows.Forms.Button();
            this.panelQty = new System.Windows.Forms.Panel();
            this.btnPlus = new System.Windows.Forms.Button();
            this.lblQtyVal = new System.Windows.Forms.Label();
            this.btnMinus = new System.Windows.Forms.Button();
            this.panelFooter.SuspendLayout();
            this.panelQty.SuspendLayout();
            this.SuspendLayout();

            // lblItemCategory
            this.lblItemCategory.AutoSize = false;
            this.lblItemCategory.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblItemCategory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.lblItemCategory.Location = new System.Drawing.Point(20, 15);
            this.lblItemCategory.Name = "lblItemCategory";
            this.lblItemCategory.Size = new System.Drawing.Size(460, 20);
            this.lblItemCategory.TabIndex = 0;
            this.lblItemCategory.Text = "CHICKEN";
            this.lblItemCategory.TextAlign = System.Drawing.ContentAlignment.TopCenter;

            // lblItemName
            this.lblItemName.AutoSize = false;
            this.lblItemName.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblItemName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblItemName.Location = new System.Drawing.Point(20, 35);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(460, 35);
            this.lblItemName.TabIndex = 1;
            this.lblItemName.Text = "1-pc. Chickenjoy w/ Drink";
            this.lblItemName.TextAlign = System.Drawing.ContentAlignment.TopCenter;

            // lblEmojiVisual
            this.lblEmojiVisual.AutoSize = false;
            this.lblEmojiVisual.Font = new System.Drawing.Font("Segoe UI Emoji", 72F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblEmojiVisual.Location = new System.Drawing.Point(20, 75);
            this.lblEmojiVisual.Name = "lblEmojiVisual";
            this.lblEmojiVisual.Size = new System.Drawing.Size(460, 130);
            this.lblEmojiVisual.TabIndex = 2;
            this.lblEmojiVisual.Text = "🍗";
            this.lblEmojiVisual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // flpModifiers
            this.flpModifiers.AutoScroll = true;
            this.flpModifiers.Location = new System.Drawing.Point(20, 215);
            this.flpModifiers.Name = "flpModifiers";
            this.flpModifiers.Size = new System.Drawing.Size(460, 255);
            this.flpModifiers.TabIndex = 3;

            // panelFooter
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Controls.Add(this.btnCancel);
            this.panelFooter.Controls.Add(this.btnAddToOrder);
            this.panelFooter.Controls.Add(this.panelQty);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 480);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(500, 120);
            this.panelFooter.TabIndex = 4;

            // btnCancel
            this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnCancel.Location = new System.Drawing.Point(20, 65);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.TabIndex = 2;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.BtnCancel_Click);

            // btnAddToOrder
            this.btnAddToOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.btnAddToOrder.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddToOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddToOrder.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnAddToOrder.ForeColor = System.Drawing.Color.White;
            this.btnAddToOrder.Location = new System.Drawing.Point(160, 65);
            this.btnAddToOrder.Name = "btnAddToOrder";
            this.btnAddToOrder.Size = new System.Drawing.Size(320, 40);
            this.btnAddToOrder.TabIndex = 1;
            this.btnAddToOrder.Text = "Add to Order - ₱0.00";
            this.btnAddToOrder.UseVisualStyleBackColor = false;
            this.btnAddToOrder.Click += new System.EventHandler(this.BtnAddToOrder_Click);

            // panelQty
            this.panelQty.Controls.Add(this.btnPlus);
            this.panelQty.Controls.Add(this.lblQtyVal);
            this.panelQty.Controls.Add(this.btnMinus);
            this.panelQty.Location = new System.Drawing.Point(150, 8);
            this.panelQty.Name = "panelQty";
            this.panelQty.Size = new System.Drawing.Size(200, 45);
            this.panelQty.TabIndex = 0;

            // btnPlus
            this.btnPlus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPlus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPlus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnPlus.Location = new System.Drawing.Point(145, 5);
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.Size = new System.Drawing.Size(35, 35);
            this.btnPlus.TabIndex = 2;
            this.btnPlus.Text = "+";
            this.btnPlus.UseVisualStyleBackColor = true;
            this.btnPlus.Click += new System.EventHandler(this.BtnPlus_Click);

            // lblQtyVal
            this.lblQtyVal.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblQtyVal.Location = new System.Drawing.Point(55, 5);
            this.lblQtyVal.Name = "lblQtyVal";
            this.lblQtyVal.Size = new System.Drawing.Size(90, 35);
            this.lblQtyVal.TabIndex = 1;
            this.lblQtyVal.Text = "1";
            this.lblQtyVal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnMinus
            this.btnMinus.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMinus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMinus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnMinus.Location = new System.Drawing.Point(20, 5);
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.Size = new System.Drawing.Size(35, 35);
            this.btnMinus.TabIndex = 0;
            this.btnMinus.Text = "−";
            this.btnMinus.UseVisualStyleBackColor = true;
            this.btnMinus.Click += new System.EventHandler(this.BtnMinus_Click);

            // FormCustomization
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(500, 600);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.flpModifiers);
            this.Controls.Add(this.lblEmojiVisual);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.lblItemCategory);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormCustomization";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Customize Your Item";
            this.panelFooter.ResumeLayout(false);
            this.panelQty.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblItemCategory;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblEmojiVisual;
        private System.Windows.Forms.FlowLayoutPanel flpModifiers;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnAddToOrder;
        private System.Windows.Forms.Panel panelQty;
        private System.Windows.Forms.Button btnPlus;
        private System.Windows.Forms.Label lblQtyVal;
        private System.Windows.Forms.Button btnMinus;
    }
}
