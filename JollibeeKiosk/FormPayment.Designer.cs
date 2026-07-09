namespace JollibeeKiosk
{
    partial class FormPayment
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
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnCard = new System.Windows.Forms.Button();
            this.btnEWallet = new System.Windows.Forms.Button();
            this.btnCounter = new System.Windows.Forms.Button();
            this.lblTerminalArrow = new System.Windows.Forms.Label();
            this.panelFooter = new System.Windows.Forms.Panel();
            this.btnBack = new System.Windows.Forms.Button();
            this.panelHeader.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();

            // panelHeader
            this.panelHeader.BackColor = System.Drawing.Color.White;
            this.panelHeader.Controls.Add(this.lblTitle);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(1000, 100);
            this.panelHeader.TabIndex = 0;

            // lblTitle
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Arial Rounded MT Bold", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1000, 100);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Select Payment Method";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // btnCard
            this.btnCard.BackColor = System.Drawing.Color.White;
            this.btnCard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCard.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnCard.FlatAppearance.BorderSize = 2;
            this.btnCard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCard.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnCard.Location = new System.Drawing.Point(70, 180);
            this.btnCard.Name = "btnCard";
            this.btnCard.Size = new System.Drawing.Size(260, 260);
            this.btnCard.TabIndex = 1;
            this.btnCard.Text = "💳\r\n\r\nCredit / Debit";
            this.btnCard.UseVisualStyleBackColor = false;
            this.btnCard.Click += new System.EventHandler(this.BtnCard_Click);

            // btnEWallet
            this.btnEWallet.BackColor = System.Drawing.Color.White;
            this.btnEWallet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEWallet.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnEWallet.FlatAppearance.BorderSize = 2;
            this.btnEWallet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEWallet.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnEWallet.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnEWallet.Location = new System.Drawing.Point(370, 180);
            this.btnEWallet.Name = "btnEWallet";
            this.btnEWallet.Size = new System.Drawing.Size(260, 260);
            this.btnEWallet.TabIndex = 2;
            this.btnEWallet.Text = "📱\r\n\r\nGCash / Maya";
            this.btnEWallet.UseVisualStyleBackColor = false;
            this.btnEWallet.Click += new System.EventHandler(this.BtnEWallet_Click);

            // btnCounter
            this.btnCounter.BackColor = System.Drawing.Color.White;
            this.btnCounter.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCounter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnCounter.FlatAppearance.BorderSize = 2;
            this.btnCounter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCounter.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.btnCounter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(33)))), ((int)(((byte)(33)))));
            this.btnCounter.Location = new System.Drawing.Point(670, 180);
            this.btnCounter.Name = "btnCounter";
            this.btnCounter.Size = new System.Drawing.Size(260, 260);
            this.btnCounter.TabIndex = 3;
            this.btnCounter.Text = "💵\r\n\r\nPay at Counter";
            this.btnCounter.UseVisualStyleBackColor = false;
            this.btnCounter.Click += new System.EventHandler(this.BtnCounter_Click);

            // lblTerminalArrow
            this.lblTerminalArrow.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTerminalArrow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(24)))), ((int)(((byte)(55)))));
            this.lblTerminalArrow.Location = new System.Drawing.Point(50, 480);
            this.lblTerminalArrow.Name = "lblTerminalArrow";
            this.lblTerminalArrow.Size = new System.Drawing.Size(900, 100);
            this.lblTerminalArrow.TabIndex = 4;
            this.lblTerminalArrow.Text = "↓↓↓  PLEASE SCAN QR OR INSERT CARD BELOW  ↓↓↓";
            this.lblTerminalArrow.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTerminalArrow.Visible = false;

            // panelFooter
            this.panelFooter.BackColor = System.Drawing.Color.White;
            this.panelFooter.Controls.Add(this.btnBack);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Location = new System.Drawing.Point(0, 635);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(1000, 85);
            this.panelFooter.TabIndex = 5;

            // btnBack
            this.btnBack.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnBack.Location = new System.Drawing.Point(30, 20);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(130, 45);
            this.btnBack.TabIndex = 0;
            this.btnBack.Text = "← Back";
            this.btnBack.UseVisualStyleBackColor = true;
            this.btnBack.Click += new System.EventHandler(this.BtnBack_Click);

            // FormPayment
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1000, 720);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.lblTerminalArrow);
            this.Controls.Add(this.btnCounter);
            this.Controls.Add(this.btnEWallet);
            this.Controls.Add(this.btnCard);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(1016, 759);
            this.Name = "FormPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "🐝 Jollibee Kiosk — Payment Method";
            this.panelHeader.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnCard;
        private System.Windows.Forms.Button btnEWallet;
        private System.Windows.Forms.Button btnCounter;
        private System.Windows.Forms.Label lblTerminalArrow;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Button btnBack;
    }
}
