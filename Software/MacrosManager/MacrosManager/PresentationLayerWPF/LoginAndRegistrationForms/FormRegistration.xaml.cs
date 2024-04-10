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
    }
}
