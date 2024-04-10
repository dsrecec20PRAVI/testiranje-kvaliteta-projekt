using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Login_and_Registration_Forms
{
    public partial class FormBiometrics : Form
    {
        public FormBiometrics()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            var form = new MainForm();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void lblBack_Click(object sender, EventArgs e)
        {
            var form = new FormRegistration();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void lblBack_MouseEnter(object sender, EventArgs e)
        {
            lblBack.ForeColor = Color.Purple;
            lblBack.Font = new Font(lblBack.Font, FontStyle.Bold);
        }

        private void lblBack_MouseLeave(object sender, EventArgs e)
        {
            lblBack.ForeColor = Color.FromArgb(32, 190, 200);
            lblBack.Font = new Font(lblBack.Font, FontStyle.Bold);
        }
    }
}
