using System;
using System.Windows.Forms;
using GameStoreSystem.Services;

namespace GameStoreSystem.Forms
{
    public partial class ucUserRecharge : UserControl
    {
        private readonly UserDashboard _parent;
        private readonly OrderService _orderService = new OrderService();

        public ucUserRecharge(UserDashboard parent)
        {
            InitializeComponent();
            _parent = parent;
        }

        private void btnConfirmRecharge_Click(object sender, EventArgs e)
        {
            decimal amount = numRechargeAmount.Value;
            if (amount <= 0)
            {
                MessageBox.Show("Please enter an amount greater than 0৳.", "Invalid Input");
                return;
            }

            if (_orderService.RechargeWallet(_parent.CurrentUser.UserID, amount))
            {
                MessageBox.Show($"Wallet funds successfully added! ({amount:C0} loaded)", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 1. Add the funds to the active session user profile memory securely
                _parent.CurrentUser.Balance += amount;

                // 2. Clear out the numeric entry box back to zero
                numRechargeAmount.Value = 0;
            }
        }

        private void ucUserRecharge_Load(object sender, EventArgs e)
        {

        }
    }
}