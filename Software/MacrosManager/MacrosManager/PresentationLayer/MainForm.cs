using PresentationLayer.Main_Form_Content;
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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            SetToday();
        }

        private void pbToday_Click(object sender, EventArgs e)
        {
            SetToday();
        }

        private void lblToday_Click(object sender, EventArgs e)
        {
            SetToday();
        }

        private void pbLog_Click(object sender, EventArgs e)
        {
            SetLog();
        }

        private void lblLog_Click(object sender, EventArgs e)
        {
            SetLog();
        }

        private void pbStats_Click(object sender, EventArgs e)
        {
            SetStats();
        }

        private void lblStats_Click(object sender, EventArgs e)
        {
            SetStats();
        }

        private void pbFood_Click(object sender, EventArgs e)
        {
            SetFood();
        }

        private void lblFood_Click(object sender, EventArgs e)
        {
            SetFood();
        }

        private void pbProfile_Click(object sender, EventArgs e)
        {
            SetProfile();
        }

        private void lblProfile_Click(object sender, EventArgs e)
        {
            SetProfile();
        }

        private void SetToday()
        {
            SetNavigation(pbToday, lblToday);

            LoadContent(new UserControlToday());
        }

        private void SetLog()
        {
            SetNavigation(pbLog, lblLog);

            LoadContent(new UserControlLog());
        }

        private void SetStats()
        {
            SetNavigation(pbStats, lblStats);

            LoadContent(new UserControlStats());
        }

        private void SetFood()
        {
            SetNavigation(pbFood, lblFood);

            LoadContent(new UserControlFood());
        }
        private void SetProfile()
        {
            SetNavigation(pbProfile, lblProfile);

            LoadContent(new UserControlProfile());
        }

        public void LoadContent(UserControl content)
        {
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(content);
        }

        private void SetNavigation(PictureBox icon, Label label)
        {
            MoveNavigationIndicator(icon);
            RefreshLabels();
            SetBoldText(label);
        }

        private void SetBoldText(Label label)
        {
            label.Font = new Font(label.Font, FontStyle.Bold);
        }

        private void RefreshLabels()
        {
            lblToday.Font = new Font(lblToday.Font, FontStyle.Regular);
            lblLog.Font = new Font(lblLog.Font, FontStyle.Regular);
            lblStats.Font = new Font(lblStats.Font, FontStyle.Regular);
            lblFood.Font = new Font(lblFood.Font, FontStyle.Regular);
            lblProfile.Font = new Font(lblProfile.Font, FontStyle.Regular);
        }

        private void MoveNavigationIndicator(PictureBox icon)
        {
            pnlNavigationIndicator.Location = new Point(pnlNavigationIndicator.Location.X, icon.Location.Y);
            pnlNavigationIndicator.Height = icon.Height;
        }
    }
}
