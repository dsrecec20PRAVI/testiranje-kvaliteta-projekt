using BusinessLayer.Services;
using DataLayer;
using EntityLayer.Singletons;
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.Wpf;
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
                OpenPdfFile("MacrosManagerRegAndBio.pdf");
            }
        }


        /// <summary>
        /// This method opens a pdf file which contains instructions for specific screens
        /// It takes the main root of the project, opens up the Resources folder, gets the pdf and than it gives it the values
        /// needed to be shown properly in a newely made window.
        /// ScrollViewer is declared only for the responsibility of the window, so people can scroll if their screen is too small
        /// </summary>
        /// <author>Duje Blažević</author>
        private void OpenPdfFile(string fileName)
        {

            try
            {
                string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
                string resourcesPath = System.IO.Path.Combine("Resources", fileName);
                string filePath = System.IO.Path.Combine(appDirectory, resourcesPath);

                var pdfViewer = new PdfViewer()
                {
                    Width = double.NaN,
                    Height = double.NaN,
                    SizeMode = SizeModes.FitToWidth,
                    Document = PdfDocument.Load(filePath),
                };

                pdfViewer.Document = PdfDocument.Load(filePath);

                var scrollViewer = new ScrollViewer
                {
                    Content = pdfViewer,
                    HorizontalScrollBarVisibility = ScrollBarVisibility.Visible,
                    VerticalScrollBarVisibility = ScrollBarVisibility.Visible,
                    CanContentScroll = true,
                };

                {
                    scrollViewer.PreviewMouseWheel += (sender, e) =>
                        e.Handled = true;
                };

                pdfViewer.Focus();

                var pdfViewerWindow = new Window
                {
                    Content = scrollViewer,
                    Title = "Login",
                    Width = double.NaN,
                    Height = double.NaN,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen,
                };

                scrollViewer.Focus();
                pdfViewerWindow.Show();
            }
            catch (System.IO.FileNotFoundException ex)
            {
                MessageBox.Show($"PDF file not found.   {ex.Message} ", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening PDF: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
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
