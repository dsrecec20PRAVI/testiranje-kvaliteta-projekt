using DataLayer;
using EntityLayer.Singletons;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Main_Form_Content
{
    public partial class UserControlProfile : UserControl
    {
        public UserControlProfile()
        {
            InitializeComponent();
        }

        private void UserControlProfile_Load(object sender, EventArgs e)
        {
            LoadDailyGoals();
            SetSaveButtonEnabled(false);
            SetRefreshButton(false);
            SetDailyGoalsInputsEnabled(false);
        }

        private void SetDailyGoalsInputsEnabled(bool enabled)
        {
            txtProtein.Enabled = enabled;
            txtFiber.Enabled = enabled;
            txtFat.Enabled = enabled;
            txtCarbs.Enabled = enabled;
            txtWater.Enabled = enabled;
            txtCalories.Enabled = enabled;
        }

        private void SetRefreshButton(bool enabled)
        {
            pbRefresh.Visible = enabled;
        }

        private void SetSaveButtonEnabled(bool enabled)
        {
            if (enabled)
            {
                btnSave.Enabled = true;
                btnSave.BackColor = Color.FromArgb(32, 190, 200);
            }
            else
            {
                btnSave.Enabled = false;
                btnSave.BackColor = Color.FromArgb(197, 197, 197);
            }
        }

        private void LoadDailyGoals()
        {
            User user = LoggedUserSingleton.Instance.User;
            //TO DO get user goals from user
        }

        private void pbSettings_Click(object sender, EventArgs e)
        {

        }

        private void pbCustomerSupport_Click(object sender, EventArgs e)
        {
            SetCustomerSupport();
        }

        private void SetCustomerSupport()
        {
            if (this.ParentForm is MainForm mainForm)
            {
                mainForm.LoadContent(new UserControlCustomerSupport()); 
            }
        }

        private void pbCustomerSupport_MouseEnter(object sender, EventArgs e)
        {
            pbCustomerSupport.BackColor = Color.FromArgb(204, 32, 190, 200);
        }

        private void pbCustomerSupport_MouseLeave(object sender, EventArgs e)
        {
            pbCustomerSupport.BackColor = Color.White;
        }

        private void pbCustomerSupport_MouseHover(object sender, EventArgs e)
        {
            pbCustomerSupport.Cursor = Cursors.Hand;
        }

        private void pbRefresh_Click(object sender, EventArgs e)
        {
            RefreshAllDailyGoalInputs();
        }

        private void RefreshAllDailyGoalInputs()
        {
            txtProtein.Text = "0";
            txtFiber.Text = "0";
            txtFat.Text = "0";
            txtCarbs.Text = "0";
            txtWater.Text = "0";
            txtCalories.Text = "0";
        }
    }
}
