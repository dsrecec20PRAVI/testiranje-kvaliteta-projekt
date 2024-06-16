using PresentationLayerWPF.Verifiers;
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

namespace PresentationLayerWPF.MainFormContent
{
    /// <summary>
    /// Interaction logic for UserControlMacrosCalculator.xaml
    /// </summary>
    public partial class UserControlMacrosCalculator : UserControl
    {
        public UserControlMacrosCalculator()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            MainFormGuiManager.SetMainFormContent(new UserControlGoals());
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeTextBoxVerificiation();
        }

        private void InitializeTextBoxVerificiation()
        {
            txtWeight.PreviewTextInput += DoubleTextBoxVerifier.PreviewTextInputHandler;
            txtWeight.PreviewKeyDown += DoubleTextBoxVerifier.PreviewKeyDownHandler;
            txtHeight.PreviewTextInput += DoubleTextBoxVerifier.PreviewTextInputHandler;
            txtHeight.PreviewKeyDown += DoubleTextBoxVerifier.PreviewKeyDownHandler;
            txtAge.PreviewTextInput += DoubleTextBoxVerifier.PreviewTextInputHandler;
            txtAge.PreviewKeyDown += DoubleTextBoxVerifier.PreviewKeyDownHandler;
        }
    }
}
