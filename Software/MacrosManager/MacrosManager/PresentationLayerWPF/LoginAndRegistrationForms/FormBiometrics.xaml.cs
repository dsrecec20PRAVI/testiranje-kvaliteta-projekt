using BusinessLayer.Services;
using DataLayer;
using EntityLayer.Singletons;
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.Wpf;
using PresentationLayerWPF.PDFHelper;
using PresentationLayerWPF.Verifiers;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace PresentationLayerWPF.Login_and_Registration_Forms
{
    /// <summary>
    /// Interaction logic for FormBiometrics.xaml
    /// </summary>
    public partial class FormBiometrics : Window
    {
        private User user;
        public FormBiometrics(User user)
        {
            InitializeComponent();
            WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            this.user = user;
        }

        private void btnRegister_Click(object sender, RoutedEventArgs e)
        {
            if( RegistrationVerifier.IsValidName(txtLastname.Text) && 
                RegistrationVerifier.IsValidName(txtName.Text) &&
                DoubleTextBoxVerifier.IsValidDoubleWithOneDecimal(txtWeight.Text) &&
                DoubleTextBoxVerifier.IsValidDoubleWithOneDecimal(txtHeight.Text) &&
                dpDateOfBirth.SelectedDate.HasValue
                )
            {
                GetUserDataFromForm();
                UserService userService = new UserService();
                if (userService.Exists(user))
                {
                    MessageBox.Show("Korisnik vec postoji!");
                } else
                {
                    userService.AddUser(user);
                    AddBiometricsLogs(user);

                    LoggedUserSingleton.Instance.LogIn(user);
                    MainForm mainForm = new MainForm();
                    mainForm.Show();
                    Close();
                }
            } else
            {
                MessageBox.Show("Ispravite unos podataka!");
            }
        }

        private void AddBiometricsLogs(User user)
        {
            BiometricsLogsService biometricsLogsService = new BiometricsLogsService();
            BiometricsLog biometricsLog = new BiometricsLog();

            biometricsLog.date = DateTime.Now;
            biometricsLog.idUser = user.id;
            
            biometricsLog.idBiometrics = 1;
            biometricsLog.value = decimal.Parse(txtWeight.Text);
            biometricsLogsService.Add(biometricsLog);
            
            biometricsLog.idBiometrics = 2;           
            biometricsLog.value = decimal.Parse(txtHeight.Text);
            biometricsLogsService.Add(biometricsLog);
        }

        private void GetUserDataFromForm()
        {
            user.name = txtName.Text;
            user.lastname = txtLastname.Text;
            user.isAdmin = false;
            user.dateOfBirth = (DateTime)dpDateOfBirth.SelectedDate;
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
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
            Close();
        }

        private void FormBiometrics_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                PdfFileManager.OpenPdf("MacrosManagerRegAndBio.pdf");
            }
        }

        private void txtHeight_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!DoubleTextBoxVerifier.IsValidDoubleWithOneDecimal(txtHeight.Text))
            {
                MessageBox.Show("Krivi unos visine. Unesite broj sa jednom decimalom.");
            }
        }

        private void txtWeight_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!DoubleTextBoxVerifier.IsValidDoubleWithOneDecimal(txtWeight.Text))
            {
                MessageBox.Show("Krivi unos tezine. Unesite broj sa jednom decimalom.");
            }
        }

        private void txtName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!RegistrationVerifier.IsValidName(txtName.Text))
            {
                MessageBox.Show("Krivi unos imena.");
            }
        }

        private void txtLastname_LostFocus(object sender, RoutedEventArgs e)
        {
            if (!RegistrationVerifier.IsValidName(txtLastname.Text))
            {
                MessageBox.Show("Krivi unos prezimena.");
            }
        }
    }
}
