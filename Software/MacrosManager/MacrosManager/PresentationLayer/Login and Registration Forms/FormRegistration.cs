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
    public partial class FormRegistration : Form
    {
        public FormRegistration()
        {
            InitializeComponent();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormRegistration_Load(object sender, EventArgs e)
        {
            rbtnNotSelected.Checked = true;
        }


        private void pbBack_Click(object sender, EventArgs e)
        {
            var form = new FormLogin();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void pbBack_MouseHover(object sender, EventArgs e)
        {
            pbBack.Cursor = Cursors.Hand;
        }

        private void pbBack_MouseEnter(object sender, EventArgs e)
        {
            pbBack.BackColor = Color.FromArgb(80, 190, 200); 
        }

        private void pbBack_MouseLeave(object sender, EventArgs e)
        {
            pbBack.BackColor = Color.FromArgb(32, 190, 200); 
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            var form = new FormBiometrics();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void lblLogin_Click(object sender, EventArgs e)
        {
            var form = new FormLogin();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void lblLogin_MouseEnter(object sender, EventArgs e)
        {
            lblLogin.ForeColor = Color.Purple;
            lblLogin.Font = new Font(lblLogin.Font, FontStyle.Bold);
        }

        private void lblLogin_MouseLeave(object sender, EventArgs e)
        {
            lblLogin.ForeColor = Color.FromArgb(32, 190, 200);
            lblLogin.Font = new Font(lblLogin.Font, FontStyle.Bold);
        }
    }
}
