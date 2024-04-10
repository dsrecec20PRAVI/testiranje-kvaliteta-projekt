using BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PresentationLayer.Main_Form_Content
{
    public partial class UserControlFood : UserControl
    {
        private FoodService foodService;
        public UserControlFood()
        {
            InitializeComponent();
            foodService = new FoodService();

            Controls.Add(dgvFood);

            UserControlFood_Load(this, EventArgs.Empty);
        }

        private void UserControlFood_Load(object sender, EventArgs e) {
            dgvFood.DataSource = foodService.GetAllFoods();
            dgvFood.Columns["logs"].Visible = false;
            dgvFood.Columns["nutrientFoodAssociations"].Visible = false;
            dgvFood.Columns["users"].Visible = false;
        }

        private void btnApplyFilter_Click(object sender, EventArgs e) {
            string filter = txtFoodSearch.Text;
            dgvFood.DataSource = foodService.GetAllFoodsByFilter(filter);
        }
    }
}
