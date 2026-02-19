using lab16.Mediator;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace lab16
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dialog = new AuthenticationDialog(lstOutput);
        }

        private AuthenticationDialog dialog;


        private void btnOk_Click(object sender, EventArgs e)
        {
            dialog.loginUsername.Text = txtUsername.Text;
            dialog.loginPassword.Text = txtPassword.Text;
            dialog.okBtn.Click();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            dialog.cancelBtn.Click();
        }

        private void chkMode_CheckedChanged(object sender, EventArgs e)
        {
            dialog.loginOrRegisterChkBx.Check();
        }
    }
}
