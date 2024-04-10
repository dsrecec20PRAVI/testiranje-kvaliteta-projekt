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

namespace PresentationLayerWPF.Login_and_Registration_Forms
{
    /// <summary>
    /// Interaction logic for FormBiometrics.xaml
    /// </summary>
    public partial class FormBiometrics : Window
    {
        public FormBiometrics()
        {
            InitializeComponent();
            WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            MainForm mainForm = new MainForm();
            mainForm.Show();
            Close();
        }

        private void btnBackRegister_Click(object sender, RoutedEventArgs e)
        {
            FormRegistration formRegistration = new FormRegistration();
            formRegistration.Show();
            Close();
        }

        private void StackPanel_MouseLeave(object sender, MouseEventArgs e)
        {
            ((StackPanel)sender).Background = new SolidColorBrush(Color.FromArgb(255, 32, 190, 200));
        }

        private void StackPanel_MouseEnter(object sender, MouseEventArgs e)
        {
            ((StackPanel)sender).Background = new SolidColorBrush(Color.FromArgb(255, 32, 190, 180));
        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            FormRegistration formLogin = new FormRegistration();
            formLogin.Show();
            Close();
        }
    }
}
