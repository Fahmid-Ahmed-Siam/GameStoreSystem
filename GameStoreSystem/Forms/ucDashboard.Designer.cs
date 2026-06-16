namespace GameStoreSystem.Forms
{
    partial class ucDashboard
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
            this.panalTotalSales = new System.Windows.Forms.Panel();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblTotalSales = new System.Windows.Forms.Label();
            this.panelTotalGames = new System.Windows.Forms.Panel();
            this.lblGameInventory = new System.Windows.Forms.Label();
            this.lblTotalGames = new System.Windows.Forms.Label();
            this.panelTotalUsers = new System.Windows.Forms.Panel();
            this.lblRegisteredCustomers = new System.Windows.Forms.Label();
            this.lblTotalUsers = new System.Windows.Forms.Label();
            this.panalTotalSales.SuspendLayout();
            this.panelTotalGames.SuspendLayout();
            this.panelTotalUsers.SuspendLayout();
            this.SuspendLayout();
            // 
            // panalTotalSales
            // 
            this.panalTotalSales.Controls.Add(this.lblTotalRevenue);
            this.panalTotalSales.Controls.Add(this.lblTotalSales);
            this.panalTotalSales.Location = new System.Drawing.Point(0, 0);
            this.panalTotalSales.Name = "panalTotalSales";
            this.panalTotalSales.Size = new System.Drawing.Size(202, 450);
            this.panalTotalSales.TabIndex = 0;
            // 
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Location = new System.Drawing.Point(41, 24);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(112, 20);
            this.lblTotalRevenue.TabIndex = 1;
            this.lblTotalRevenue.Text = "Total Revenue";
            // 
            // lblTotalSales
            // 
            this.lblTotalSales.AutoSize = true;
            this.lblTotalSales.Location = new System.Drawing.Point(83, 194);
            this.lblTotalSales.Name = "lblTotalSales";
            this.lblTotalSales.Size = new System.Drawing.Size(22, 20);
            this.lblTotalSales.TabIndex = 0;
            this.lblTotalSales.Text = "0 ";
            // 
            // panelTotalGames
            // 
            this.panelTotalGames.Controls.Add(this.lblGameInventory);
            this.panelTotalGames.Controls.Add(this.lblTotalGames);
            this.panelTotalGames.Location = new System.Drawing.Point(200, 0);
            this.panelTotalGames.Name = "panelTotalGames";
            this.panelTotalGames.Size = new System.Drawing.Size(196, 450);
            this.panelTotalGames.TabIndex = 1;
            // 
            // lblGameInventory
            // 
            this.lblGameInventory.AutoSize = true;
            this.lblGameInventory.Location = new System.Drawing.Point(34, 24);
            this.lblGameInventory.Name = "lblGameInventory";
            this.lblGameInventory.Size = new System.Drawing.Size(122, 20);
            this.lblGameInventory.TabIndex = 2;
            this.lblGameInventory.Text = "Game Inventory";
            // 
            // lblTotalGames
            // 
            this.lblTotalGames.AutoSize = true;
            this.lblTotalGames.Location = new System.Drawing.Point(81, 194);
            this.lblTotalGames.Name = "lblTotalGames";
            this.lblTotalGames.Size = new System.Drawing.Size(22, 20);
            this.lblTotalGames.TabIndex = 1;
            this.lblTotalGames.Text = " 0";
            // 
            // panelTotalUsers
            // 
            this.panelTotalUsers.Controls.Add(this.lblRegisteredCustomers);
            this.panelTotalUsers.Controls.Add(this.lblTotalUsers);
            this.panelTotalUsers.Location = new System.Drawing.Point(392, 0);
            this.panelTotalUsers.Name = "panelTotalUsers";
            this.panelTotalUsers.Size = new System.Drawing.Size(188, 450);
            this.panelTotalUsers.TabIndex = 2;
            this.panelTotalUsers.Paint += new System.Windows.Forms.PaintEventHandler(this.panelTotalUsers_Paint);
            // 
            // lblRegisteredCustomers
            // 
            this.lblRegisteredCustomers.AutoSize = true;
            this.lblRegisteredCustomers.Location = new System.Drawing.Point(10, 24);
            this.lblRegisteredCustomers.Name = "lblRegisteredCustomers";
            this.lblRegisteredCustomers.Size = new System.Drawing.Size(168, 20);
            this.lblRegisteredCustomers.TabIndex = 3;
            this.lblRegisteredCustomers.Text = "Registered Customers";
            // 
            // lblTotalUsers
            // 
            this.lblTotalUsers.AutoSize = true;
            this.lblTotalUsers.Location = new System.Drawing.Point(74, 194);
            this.lblTotalUsers.Name = "lblTotalUsers";
            this.lblTotalUsers.Size = new System.Drawing.Size(18, 20);
            this.lblTotalUsers.TabIndex = 2;
            this.lblTotalUsers.Text = "0";
            // 
            // ucDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panelTotalUsers);
            this.Controls.Add(this.panelTotalGames);
            this.Controls.Add(this.panalTotalSales);
            this.Name = "ucDashboard";
            this.Size = new System.Drawing.Size(580, 450);
            this.panalTotalSales.ResumeLayout(false);
            this.panalTotalSales.PerformLayout();
            this.panelTotalGames.ResumeLayout(false);
            this.panelTotalGames.PerformLayout();
            this.panelTotalUsers.ResumeLayout(false);
            this.panelTotalUsers.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panalTotalSales;
        private System.Windows.Forms.Panel panelTotalGames;
        private System.Windows.Forms.Panel panelTotalUsers;
        private System.Windows.Forms.Label lblTotalSales;
        private System.Windows.Forms.Label lblTotalGames;
        private System.Windows.Forms.Label lblTotalUsers;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblGameInventory;
        private System.Windows.Forms.Label lblRegisteredCustomers;
    }
}
