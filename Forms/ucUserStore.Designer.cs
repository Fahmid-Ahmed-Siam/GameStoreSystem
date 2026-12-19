namespace GameStoreSystem.Forms
{
    partial class ucUserStore
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dgvShopGames = new System.Windows.Forms.DataGridView();
            this.bntBuy = new System.Windows.Forms.Button();
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblBalance = new System.Windows.Forms.Label();
            this.lblWelcome = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvShopGames)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvShopGames
            // 
            this.dgvShopGames.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvShopGames.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvShopGames.Location = new System.Drawing.Point(39, 122);
            this.dgvShopGames.Name = "dgvShopGames";
            this.dgvShopGames.RowHeadersWidth = 62;
            this.dgvShopGames.RowTemplate.Height = 28;
            this.dgvShopGames.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvShopGames.Size = new System.Drawing.Size(493, 239);
            this.dgvShopGames.TabIndex = 3;
            this.dgvShopGames.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvShopGames_CellClick);
            // 
            // bntBuy
            // 
            this.bntBuy.Location = new System.Drawing.Point(224, 377);
            this.bntBuy.Name = "bntBuy";
            this.bntBuy.Size = new System.Drawing.Size(90, 36);
            this.bntBuy.TabIndex = 4;
            this.bntBuy.Text = "Purchase";
            this.bntBuy.UseVisualStyleBackColor = true;
            this.bntBuy.Click += new System.EventHandler(this.btnBuy_Click);
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.lblBalance);
            this.panelHeader.Controls.Add(this.lblWelcome);
            this.panelHeader.Location = new System.Drawing.Point(39, 36);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(493, 61);
            this.panelHeader.TabIndex = 5;
            // 
            // lblBalance
            // 
            this.lblBalance.AutoSize = true;
            this.lblBalance.Location = new System.Drawing.Point(351, 16);
            this.lblBalance.Name = "lblBalance";
            this.lblBalance.Size = new System.Drawing.Size(79, 20);
            this.lblBalance.TabIndex = 1;
            this.lblBalance.Text = "Balance : ";
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Location = new System.Drawing.Point(69, 16);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(87, 20);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Welcome ! ";
            // 
            // ucUserStore
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.bntBuy);
            this.Controls.Add(this.dgvShopGames);
            this.Name = "ucUserStore";
            this.Size = new System.Drawing.Size(581, 450);
            this.Load += new System.EventHandler(this.ucUserStore_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvShopGames)).EndInit();
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvShopGames;
        private System.Windows.Forms.Button bntBuy;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblBalance;
        private System.Windows.Forms.Label lblWelcome;
    }
}
