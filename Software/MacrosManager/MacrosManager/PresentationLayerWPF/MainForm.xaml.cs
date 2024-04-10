using DataLayer;
using PresentationLayerWPF;
using PresentationLayerWPF.Main_Form_Content;
using PresentationLayerWPF.MainFormContent;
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



namespace PresentationLayerWPF
{
    /// <summary>
    /// Interaction logic for MainForm.xaml
    /// </summary>
    public partial class MainForm : Window
    {
        public MainForm()
        {
            InitializeComponent();
            MainFormGuiManager.SetMainForm(this);
            WindowStartupLocation = System.Windows.WindowStartupLocation.CenterScreen;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            ContentControlMainForm.Focus();
            SetToday();
        }

        private void stackPanelToday_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SetToday();
        }

        private void stackPanelLog_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SetLog();
        }

        private void stackPanelGoals_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SetGoals();

        }

        private void stackPanelFood_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SetFood();
        }

        private void stackPanelProfile_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            SetProfile();
        }

        private void SetToday()
        {
            SetNavigation(imgToday, lblToday);

            MainFormGuiManager.SetMainFormContent(new UserControlToday());
        }

        private void SetLog()
        {
            SetNavigation(imgLog, lblLog);

            MainFormGuiManager.SetMainFormContent(new UserControlLog());
        }

        private void SetGoals()
        {
            SetNavigation(imgStats, lblStats);

            MainFormGuiManager.SetMainFormContent(new UserControlGoals());
        }

        private void SetFood()
        {
            SetNavigation(imgFood, lblFood);

            MainFormGuiManager.SetMainFormContent(new UserControlFood());
        }
        private void SetProfile()
        {
            SetNavigation(imgProfile, lblProfile);

            MainFormGuiManager.SetMainFormContent(new UserControlProfile());
        }

        private void SetNavigation(Image icon, Label label)
        {
            RefreshLabels();
            SetBoldText(label);
        }

        private void SetBoldText(Label label)
        {
            label.FontWeight = FontWeights.Bold;
        }

        private void RefreshLabels()
        {
            lblToday.FontWeight = FontWeights.Regular;
            lblLog.FontWeight = FontWeights.Regular;
            lblStats.FontWeight = FontWeights.Regular;
            lblFood.FontWeight = FontWeights.Regular;
            lblProfile.FontWeight = FontWeights.Regular;
        }


        

    }
}
