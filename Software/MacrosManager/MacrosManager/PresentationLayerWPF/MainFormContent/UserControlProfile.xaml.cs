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
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Indexes;
using EntityLayer;
using EntityLayer.Singletons;
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.Wpf;
using PresentationLayerWPF.Login_and_Registration_Forms;

namespace PresentationLayerWPF.Main_Form_Content
{
    /// <summary>
    /// Interaction logic for UserControlProfile.xaml
    /// </summary>
    public partial class UserControlProfile : UserControl
    {

        /// <summary>
        /// Initializes all the textboxes on readonly, 
        /// so you can't immediately edit them, it gets the age by getting the date now and other biometrics from the logs
        /// </summary>
        /// <author>Duje Blažević</author>
        public UserControlProfile()
        {
            InitializeComponent();

            DateTime dateOfBirth = LoggedUserSingleton.Instance.User.dateOfBirth;
            bool sex = LoggedUserSingleton.Instance.User.sex;
            int ageInYears = CalculateAgeInYears(dateOfBirth, DateTime.Now);
            string gender = WhatGender(sex);
            string biometricHeight = BiometricsOfUserHeight(LoggedUserSingleton.Instance.User.id);
            string biometricWeight = BiometricsOfUserWeight(LoggedUserSingleton.Instance.User.id);


            Loaded += UserControlProfile_Loaded;
            txtHeight.IsReadOnly = true;
            txtWeight.IsReadOnly = true;
            txtAge.IsReadOnly = true;
            txtSex.IsReadOnly = true;


            txtHeight.Text = biometricHeight;
            txtWeight.Text = biometricWeight;
            txtSex.Text = gender;
            txtAge.Text = ageInYears.ToString();
        }

        /// <summary>
        /// This method calls upon the methods in the Service file, 
        /// that fetches data through a query in BiometricsLogRepository and it gets the list of the users 
        /// Weight, and by the date added it filters the date that is the soonest
        /// </summary>
        /// <author>Duje Blažević</author>
        private string BiometricsOfUserWeight(int id)
        {
            BiometricsLogsService biometricsLogsService = new BiometricsLogsService();

            List<BiometricsLog> biometricsList = biometricsLogsService.GetAllFromUser(id);

            return biometricsList.Where(b => b.idBiometrics == 1).OrderByDescending(b => b.date).LastOrDefault().value.ToString("F2");
        }


        /// <summary>
        /// This method calls upon the methods in the Service file, 
        /// that fetches data through a query in BiometricsLogRepository and it gets the list of the users 
        /// Height, and by the date added it filters the date that is the soonest
        /// </summary>
        /// <author>Duje Blažević</author>
        private string BiometricsOfUserHeight(int id)
        {
            BiometricsLogsService biometricsLogsService = new BiometricsLogsService();
            
            List<BiometricsLog> biometricsList = biometricsLogsService.GetAllFromUser(id);

            return biometricsList.Where(b => b.idBiometrics == 2).OrderByDescending(b => b.date).LastOrDefault().value.ToString("F2");
        }



        /// <summary>
        /// Calculates the age with the available Date of birth from the logged user.
        /// </summary>
        /// <author>Duje Blažević</author>
        private int CalculateAgeInYears(DateTime dateOfBirth, DateTime currentDate)
        {
            int age = currentDate.Year - dateOfBirth.Year;

            if (currentDate.Month < dateOfBirth.Month || (currentDate.Month == dateOfBirth.Month && currentDate.Day < dateOfBirth.Day))
            {
                age--;
            }

            return age;
        }

        /// <summary>
        /// Method that just returns the gender with a string value, because the value 'sex' is a bool variable
        /// </summary>
        /// <author>Duje Blažević</author>
        private string WhatGender(bool isGender)
        {
            if (isGender)
            {
                return "Male";
            }
            else
            {
                return "Female";
            }
        }

        private void UserControlProfile_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }

        private void ImageCustomerSupport_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            UserControlCustomerSupport userControl = new UserControlCustomerSupport();

            ContentControl contentControl = this.Parent as ContentControl;

            if (contentControl != null)
            {
                contentControl.Content = userControl;
            }

        }
        private void UserControlProfile_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                OpenPdfFile("MacrosManagerProfile.pdf");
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

        private void ImageAchievements_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {

        }

        /// <summary>
        /// This method just sets a lot of XAML attributes dynamically. The main reason for this was to simplify dynamical changes
        /// of the UI elements. By using XAML over cs, it would have been a little bit more complex with definitions. This way, you can just put the
        /// attributes equal to the element needed in your UI
        /// </summary>
        /// <author>Duje Blažević</author>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ImageSettings_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            btnOk.IsEnabled = true;
            txtHeight.IsReadOnly = false;
            txtWeight.IsReadOnly = false;

            txtHeight.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#20BEC8"));
            txtWeight.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#20BEC8"));
            txtAge.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#20BEC8"));
            txtSex.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#20BEC8"));


            txtHeight.BorderThickness = new Thickness(1);
            txtWeight.BorderThickness = new Thickness(1);
            txtAge.BorderThickness = new Thickness(1);
            txtSex.BorderThickness = new Thickness(1);
        }

        /// <summary>
        /// This method enables action buttons for usage in the UI. It also higlights the borders from the text boxes as it is easier to 
        /// distinguish is it editet or no
        /// </summary>
        /// <author>Duje Blažević</author>
        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            BiometricsLogsService biometricsLogsService = new BiometricsLogsService();

            BiometricsLog biometricsLog = new BiometricsLog()
            {
                id = IndexManager.GetNextId<BiometricsLog>(),
                date = DateTime.Now,
                value = Convert.ToDecimal(txtHeight.Text),
                idUser = LoggedUserSingleton.Instance.User.id,
                idBiometrics = 2
            };

            AddBiometrics(biometricsLog, biometricsLogsService);

            biometricsLog.id = IndexManager.GetNextId<BiometricsLog>();
            biometricsLog.value = Convert.ToDecimal(txtWeight.Text);
            biometricsLog.idBiometrics = 1;

            AddBiometrics(biometricsLog, biometricsLogsService);

            btnOk.IsEnabled = false;
            txtHeight.IsReadOnly = true;
            txtWeight.IsReadOnly = true;


            txtHeight.BorderBrush = new SolidColorBrush(Colors.LightGray);
            txtWeight.BorderBrush = new SolidColorBrush(Colors.LightGray);
            txtAge.BorderBrush = new SolidColorBrush(Colors.LightGray);
            txtSex.BorderBrush = new SolidColorBrush(Colors.LightGray);


            txtHeight.BorderThickness = new Thickness(1);
            txtWeight.BorderThickness = new Thickness(1);
            txtAge.BorderThickness = new Thickness(1);
            txtSex.BorderThickness = new Thickness(1);
        }

        private void AddBiometrics(BiometricsLog biometricsLog, BiometricsLogsService biometricsLogsService)
        {
            biometricsLogsService.Add(biometricsLog);
        }

        private void ImageSignOut_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Window formLogin = new FormLogin();
            formLogin.Show();

            Window.GetWindow(this).Close();
        }
    }
}