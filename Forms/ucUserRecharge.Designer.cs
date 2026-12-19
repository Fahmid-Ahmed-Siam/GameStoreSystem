namespace GameStoreSystem.Forms
{
    partial class ucUserRecharge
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
            this.lblRecharge = new System.Windows.Forms.Label();
            this.lblEnterAmount = new System.Windows.Forms.Label();
            this.numRechargeAmount = new System.Windows.Forms.NumericUpDown();
            this.bntConfirmRecharge = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numRechargeAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRecharge
            // 
            this.lblRecharge.AutoSize = true;
            this.lblRecharge.Location = new System.Drawing.Point(204, 58);
            this.lblRecharge.Name = "lblRecharge";
            this.lblRecharge.Size = new System.Drawing.Size(131, 20);
            this.lblRecharge.TabIndex = 0;
            this.lblRecharge.Text = "Recharge Center";
            // 
            // lblEnterAmount
            // 
            this.lblEnterAmount.AutoSize = true;
            this.lblEnterAmount.Location = new System.Drawing.Point(46, 155);
            this.lblEnterAmount.Name = "lblEnterAmount";
            this.lblEnterAmount.Size = new System.Drawing.Size(203, 20);
            this.lblEnterAmount.TabIndex = 1;
            this.lblEnterAmount.Text = "Enter Rercharge Amount :  ";
            // 
            // numRechargeAmount
            // 
            this.numRechargeAmount.Location = new System.Drawing.Point(291, 155);
            this.numRechargeAmount.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numRechargeAmount.Name = "numRechargeAmount";
            this.numRechargeAmount.Size = new System.Drawing.Size(225, 26);
            this.numRechargeAmount.TabIndex = 2;
            // 
            // bntConfirmRecharge
            // 
            this.bntConfirmRecharge.Location = new System.Drawing.Point(172, 253);
            this.bntConfirmRecharge.Name = "bntConfirmRecharge";
            this.bntConfirmRecharge.Size = new System.Drawing.Size(185, 43);
            this.bntConfirmRecharge.TabIndex = 3;
            this.bntConfirmRecharge.Text = "Confirm Add Funds";
            this.bntConfirmRecharge.UseVisualStyleBackColor = true;
            this.bntConfirmRecharge.Click += new System.EventHandler(this.btnConfirmRecharge_Click);
            // 
            // ucUserRecharge
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.bntConfirmRecharge);
            this.Controls.Add(this.numRechargeAmount);
            this.Controls.Add(this.lblEnterAmount);
            this.Controls.Add(this.lblRecharge);
            this.Name = "ucUserRecharge";
            this.Size = new System.Drawing.Size(581, 450);
            this.Load += new System.EventHandler(this.ucUserRecharge_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numRechargeAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRecharge;
        private System.Windows.Forms.Label lblEnterAmount;
        private System.Windows.Forms.NumericUpDown numRechargeAmount;
        private System.Windows.Forms.Button bntConfirmRecharge;
    }
}
