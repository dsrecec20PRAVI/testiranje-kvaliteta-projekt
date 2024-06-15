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
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.Wpf;
using PresentationLayerWPF.Verifiers;
using PresentationLayerWPF.PDFHelper;
using BusinessLayer.Generators;

namespace PresentationLayerWPF.Login_and_Registration_Forms
{
    /// <summary>
    /// Interaction logic for FormRegistration.xaml
    /// </summary>
    public partial class FormRegistration : Window
    {
        private User user;
        public FormRegistration()
        {
            InitializeComponent();
            WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            user = new User();
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            if (RegistrationVerifier.IsValidEmail(txtEmail.Text) && RegistrationVerifier.IsValidPassword(txtPassword.Password))
            {
                GetUserDataFromForm();
                FormBiometrics formBiometrics = new FormBiometrics(user);
                formBiometrics.Show();
                Close();
            } else
            {
                MessageBox.Show("Ispravite unos podataka");
            }
        }

        private void GetUserDataFromForm()
        {
            user.username = txtUsername.Text;
            user.email = txtEmail.Text;
            user.password = txtPassword.Password;
            if(rbtnMale.IsChecked == true)
            {
                user.sex = true;
            }
            if(rbtnFemale.IsChecked == true)
            {
                user.sex = false;
            }

        }

        private void btnReturnLogin_Click(object sender, RoutedEventArgs e)
        {
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
            Close();
        }

        private void backButton_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
            Close();
        }

        private void StackPanel_MouseEnter(object sender, MouseEventArgs e)
        {
            ((StackPanel)sender).Background = new SolidColorBrush(Color.FromArgb(255, 32, 190, 180));
        }

        private void StackPanel_MouseLeave(object sender, MouseEventArgs e)
        {
            ((StackPanel)sender).Background = new SolidColorBrush(Color.FromArgb(255, 32, 190, 200));
        }


        private void FormRegistration_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                PdfFileManager.OpenPdf("MacrosManagerRegAndBio.pdf");
            }
        }

        private void txtEmail_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!RegistrationVerifier.IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Nije unesena ispravna e-mail adresa!");
            }
        }

        private void txtPassword_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!RegistrationVerifier.IsValidPassword(txtPassword.Password))
            {
                MessageBox.Show("Password mora sadržavati slova, brojke i biti dug barem 8 znamenki!");
            }
        }

        private void btnGeneratePassword_Click(object sender, RoutedEventArgs e)
        {
            txtPassword.Password = PasswordGenerator.Generate();
        }
    }
}
