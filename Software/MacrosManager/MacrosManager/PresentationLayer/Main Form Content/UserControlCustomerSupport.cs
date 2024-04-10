using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Main_Form_Content
{
    public partial class UserControlCustomerSupport : UserControl
    {
        //private string placeholderText = "Write your feedback";
        private Color placeholderColor = SystemColors.GrayText;

        public UserControlCustomerSupport()
        {
            InitializeComponent();
            InitializePlaceholder();
        }

        private void InitializePlaceholder()
        {
            
        }

        private void UserControlCustomerSupport_Load(object sender, EventArgs e)
        {
            
        }

        private void lblDujeMail_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string mailAddress = "dblazevic21@student.foi.hr";
            string subject = "Help";

            string mailtoLink = $"mailto:{mailAddress}?subject={subject}";

            Process.Start(mailtoLink);
        }

        private void lblMarkoMail_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string mailAddress = "mcrnolate21@student.foi.hr";
            string subject = "Help";

            string mailtoLink = $"mailto:{mailAddress}?subject={subject}";

            Process.Start(mailtoLink);
        }

        private void lblVedranMail_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string mailAddress = "vdraganic21@student.foi.hr";
            string subject = "Help";

            string mailtoLink = $"mailto:{mailAddress}?subject={subject}";

            Process.Start(mailtoLink);
        }

        private void lblDomagojMail_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            string mailAddress = "dsrecec20@student.foi.hr";
            string subject = "Help";

            string mailtoLink = $"mailto:{mailAddress}?subject={subject}";

            Process.Start(mailtoLink);
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblDujeMail_MouseEnter(object sender, EventArgs e)
        {
            lblDujeMail.LinkVisited = true;
            lblDujeMail.ForeColor = Color.Purple;
        }

        private void lblDujeMail_MouseLeave(object sender, EventArgs e)
        {
            lblDujeMail.LinkVisited = false;
            lblDujeMail.ForeColor = Color.FromArgb(32, 190, 200);
        }

        private void lblMarkoMail_MouseEnter(object sender, EventArgs e)
        {
            lblMarkoMail.LinkVisited = true;
            lblMarkoMail.ForeColor = Color.Purple;
        }

        private void lblMarkoMail_MouseLeave(object sender, EventArgs e)
        {
            lblMarkoMail.LinkVisited = false;
            lblMarkoMail.ForeColor = Color.FromArgb(32, 190, 200);
        }

        private void lblVedranMail_MouseEnter(object sender, EventArgs e)
        {
            lblVedranMail.LinkVisited = true;
            lblVedranMail.ForeColor = Color.Purple;
        }

        private void lblVedranMail_MouseLeave(object sender, EventArgs e)
        {
            lblVedranMail.LinkVisited = false;
            lblVedranMail.ForeColor = Color.FromArgb(32, 190, 200);
        }

        private void lblDomagojMail_MouseEnter(object sender, EventArgs e)
        {
            lblDomagojMail.LinkVisited = true;
            lblDomagojMail.ForeColor = Color.Purple;
        }

        private void lblDomagojMail_MouseLeave(object sender, EventArgs e)
        {
            lblDomagojMail.LinkVisited = false;
            lblDomagojMail.ForeColor = Color.FromArgb(32, 190, 200);
        }
    }
}
