using PresentationLayer.Login_and_Registration_Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {
            SetStyle();
        }

        private void SetStyle()
        {
            FormBorderStyle = FormBorderStyle.FixedSingle; 
            MaximizeBox = false;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            MainForm mainForm = new MainForm();
            this.Hide();
            mainForm.ShowDialog();
            this.Close();
        }

        private void lblRegister_Click(object sender, EventArgs e)
        {
            var form = new FormRegistration();
            this.Hide();
            form.ShowDialog();
            this.Close();
        }

        private void lblRegister_MouseEnter(object sender, EventArgs e)
        {
            lblRegister.ForeColor = Color.Purple;
            lblRegister.Font = new Font(lblRegister.Font, FontStyle.Bold);
        }

        private void lblRegister_MouseLeave(object sender, EventArgs e)
        {
            lblRegister.ForeColor = Color.FromArgb(32, 190, 200);
            lblRegister.Font = new Font(lblRegister.Font, FontStyle.Bold);
        }
    }
}
