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
using System.Windows.Shapes;

namespace PresentationLayerWPF.DebugScreens
{
    /// <summary>
    /// Interaction logic for DebugScreen.xaml
    /// </summary>
    public partial class DebugScreen : Window
    {
        public DebugScreen()
        {
            InitializeComponent();
        }

        private void BtnMeasuringUnit_Click(object sender, RoutedEventArgs e)
        {
            NavigateToUserControl(new UserControlMeasuringUnit());
        }

        private void BtnIntakeType_Click(object sender, RoutedEventArgs e)
        {
            NavigateToUserControl(new UserControlIntakeType());
        }

        private void BtnGoalExpectation_Click(object sender, RoutedEventArgs e)
        {
            NavigateToUserControl(new UserControlGoalExpectation());
        }

        private void BtnTrackedItems_Click(object sender, RoutedEventArgs e)
        {
            NavigateToUserControl(new UserControlTrackedItems());
        }

        private void BtnBiometric_Click(object sender, RoutedEventArgs e)
        {
            NavigateToUserControl(new UserControlBiometric());
        }

        private void BtnUsers_Click(object sender, RoutedEventArgs e)
        {
            NavigateToUserControl(new UserControlUsers());
        }

        private void NavigateToUserControl(UserControl uc)
        {
            ContentFrame.Content = uc;
        }
    }
}
