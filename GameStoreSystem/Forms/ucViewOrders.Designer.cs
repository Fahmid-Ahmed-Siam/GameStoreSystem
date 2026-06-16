namespace GameStoreSystem.Forms
{
    partial class ucViewOrders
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
            this.dgvAdminOrders = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminOrders)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvAdminOrders
            // 
            this.dgvAdminOrders.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAdminOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvAdminOrders.Location = new System.Drawing.Point(0, 0);
            this.dgvAdminOrders.Name = "dgvAdminOrders";
            this.dgvAdminOrders.RowHeadersWidth = 62;
            this.dgvAdminOrders.RowTemplate.Height = 28;
            this.dgvAdminOrders.Size = new System.Drawing.Size(580, 450);
            this.dgvAdminOrders.TabIndex = 0;
            this.dgvAdminOrders.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAdminOrders_CellContentClick);
            // 
            // ucViewOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvAdminOrders);
            this.Name = "ucViewOrders";
            this.Size = new System.Drawing.Size(580, 450);
            ((System.ComponentModel.ISupportInitialize)(this.dgvAdminOrders)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvAdminOrders;
    }
}
