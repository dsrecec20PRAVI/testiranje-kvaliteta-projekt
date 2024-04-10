using BusinessLayer.Services;
using DataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PresentationLayerWPF.DebugScreens
{
    /// <summary>
    /// Interaction logic for UserControlGoalExpectation.xaml
    /// </summary>
    public partial class UserControlGoalExpectation : UserControl
    {
        public UserControlGoalExpectation()
        {
            InitializeComponent();
            LoadGoalExpectations();
        }

        private void btnAddGoalExpectation_Click(object sender, RoutedEventArgs e)
        {
            var goalExpectationService = new GoalExpectationService();

            GoalExpectation goalExpectation = new GoalExpectation
            {
                name = txtGoalName.Text,
                description = txtGoalDescription.Text,
            };

            goalExpectationService.Add(goalExpectation);

            LoadGoalExpectations();
        }

        private void btnDeleteGoalExpectation_Click(object sender, RoutedEventArgs e)
        {
            var goalExpectationService = new GoalExpectationService();

            GoalExpectation goalExpectation = dataGridGoalExpectations.SelectedItem as GoalExpectation;

            goalExpectationService.Delete(goalExpectation.id);

            LoadGoalExpectations();
        }

        private void LoadGoalExpectations()
        {
            var goalExpectationService = new GoalExpectationService();
            var goalExpectations = goalExpectationService.GetAll();
            dataGridGoalExpectations.ItemsSource = goalExpectations;
        }
    }
}
