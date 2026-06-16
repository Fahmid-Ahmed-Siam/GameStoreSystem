namespace GameStoreSystem.Forms
{
    partial class UserDashboard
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panelSidebar = new System.Windows.Forms.Panel();
            this.bntLogout = new System.Windows.Forms.Button();
            this.btnRecharge = new System.Windows.Forms.Button();
            this.bntHistory = new System.Windows.Forms.Button();
            this.btnStore = new System.Windows.Forms.Button();
            this.panelMain = new System.Windows.Forms.Panel();
            this.panelSidebar.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelSidebar
            // 
            this.panelSidebar.Controls.Add(this.bntLogout);
            this.panelSidebar.Controls.Add(this.btnRecharge);
            this.panelSidebar.Controls.Add(this.bntHistory);
            this.panelSidebar.Controls.Add(this.btnStore);
            this.panelSidebar.Location = new System.Drawing.Point(1, 0);
            this.panelSidebar.Name = "panelSidebar";
            this.panelSidebar.Size = new System.Drawing.Size(219, 451);
            this.panelSidebar.TabIndex = 0;
            // 
            // bntLogout
            // 
            this.bntLogout.Location = new System.Drawing.Point(-1, 339);
            this.bntLogout.Name = "bntLogout";
            this.bntLogout.Size = new System.Drawing.Size(220, 112);
            this.bntLogout.TabIndex = 3;
            this.bntLogout.Text = "Logout";
            this.bntLogout.UseVisualStyleBackColor = true;
            this.bntLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnRecharge
            // 
            this.btnRecharge.Location = new System.Drawing.Point(-4, 118);
            this.btnRecharge.Name = "btnRecharge";
            this.btnRecharge.Size = new System.Drawing.Size(223, 118);
            this.btnRecharge.TabIndex = 2;
            this.btnRecharge.Text = "Recharge Wallet";
            this.btnRecharge.UseVisualStyleBackColor = true;
            this.btnRecharge.Click += new System.EventHandler(this.btnRecharge_Click);
            // 
            // bntHistory
            // 
            this.bntHistory.Location = new System.Drawing.Point(-1, 233);
            this.bntHistory.Name = "bntHistory";
            this.bntHistory.Size = new System.Drawing.Size(220, 110);
            this.bntHistory.TabIndex = 4;
            this.bntHistory.Text = "Purchase History";
            this.bntHistory.UseVisualStyleBackColor = true;
            this.bntHistory.Click += new System.EventHandler(this.btnHistory_Click);
            // 
            // btnStore
            // 
            this.btnStore.Location = new System.Drawing.Point(-4, 0);
            this.btnStore.Name = "btnStore";
            this.btnStore.Size = new System.Drawing.Size(223, 119);
            this.btnStore.TabIndex = 1;
            this.btnStore.Text = "Browse Shop";
            this.btnStore.UseVisualStyleBackColor = true;
            this.btnStore.Click += new System.EventHandler(this.btnStore_Click);
            // 
            // panelMain
            // 
            this.panelMain.Dock = System.Windows.Forms.DockStyle.Right;
            this.panelMain.Location = new System.Drawing.Point(219, 0);
            this.panelMain.Name = "panelMain";
            this.panelMain.Size = new System.Drawing.Size(581, 450);
            this.panelMain.TabIndex = 1;
            this.panelMain.Paint += new System.Windows.Forms.PaintEventHandler(this.panelMain_Paint);
            // 
            // UserDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panelMain);
            this.Controls.Add(this.panelSidebar);
            this.Name = "UserDashboard";
            this.Text = "UserDashboard";
            this.Load += new System.EventHandler(this.UserDashboard_Load);
            this.panelSidebar.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelSidebar;
        private System.Windows.Forms.Button bntLogout;
        private System.Windows.Forms.Button btnRecharge;
        private System.Windows.Forms.Button bntHistory;
        private System.Windows.Forms.Button btnStore;
        private System.Windows.Forms.Panel panelMain;
    }
}