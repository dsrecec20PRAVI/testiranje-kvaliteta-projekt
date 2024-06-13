using BusinessLayer;
using PresentationLayerWPF.DebugScreens;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Forms.Integration;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.Wpf;
using DataLayer;
using EntityLayer.Singletons;
using BusinessLayer.Services;
using PresentationLayerWPF.PDFHelper;

namespace PresentationLayerWPF.Login_and_Registration_Forms
{
    /// <summary>
    /// Interaction logic for FormLogin.xaml
    /// </summary>
    public partial class FormLogin : Window
    {
        public FormLogin()
        {
            InitializeComponent();
            WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
            WindowsFormsHost.EnableWindowsFormsInterop();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            FoodService foodService = new FoodService();
            var foods = foodService.GetFirstEntryOfCachedFood();
            UserService userService = new UserService();

            User user = new User();
            user.email = txtEmail.Text;
            user.password = txtPassowrd.Password;

            if (userService.Exists(user))
            {
                user = userService.GetUser(txtEmail.Text, txtPassowrd.Password);
                LoggedUserSingleton.Instance.LogIn(user);
                MainForm mainForm = new MainForm();
                mainForm.Show();
                Close();
            } else
            {
                MessageBox.Show("Korisnik s tim podacima ne postoji.");
            }
        }

        private void btnGoRegister_Click(object sender, RoutedEventArgs e)
        {
            FormRegistration formRegistration = new FormRegistration();
            formRegistration.Show();
            Close();
        }

        private void btnDebug_Click(object sender, RoutedEventArgs e)
        {
            DebugScreen debugScreen = new DebugScreen();
            debugScreen.Show();
        }

        private void FormLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                PdfFileManager.OpenPdf("MacrosManagerLogin.pdf");
            }
        }
    }
}
