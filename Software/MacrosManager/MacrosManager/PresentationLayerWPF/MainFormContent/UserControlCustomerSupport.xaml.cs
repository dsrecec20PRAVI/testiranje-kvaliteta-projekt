using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using Patagames.Pdf.Net;
using Patagames.Pdf.Net.Controls.Wpf;
using PresentationLayerWPF.PDFHelper;

namespace PresentationLayerWPF.Main_Form_Content
{
    /// <summary>
    /// Interaction logic for UserControlCustomerSupport.xaml
    /// </summary>
    public partial class UserControlCustomerSupport : UserControl
    {
        public UserControlCustomerSupport()
        {
            InitializeComponent();
            Loaded += UserControlCustomerSupport_Loaded;
        }

        private void UserControlCustomerSupport_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }

        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            Process.Start(e.Uri.AbsoluteUri);
            e.Handled = true;
        }

        private void UserControlCustomerSupport_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                PdfFileManager.OpenPdf("MacrosManagerProfile.pdf");
            }
        }

        private void ImageBack_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            UserControlProfile userControlProfile = new UserControlProfile();
            ContentControl contentControl = this.Parent as ContentControl;

            if (contentControl != null)
            {
                contentControl.Content = userControlProfile;
            }
        }

        private void Hyperlink_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Hyperlink hyperlink)
            {
                hyperlink.Foreground = new SolidColorBrush(Colors.Purple);
            }
        }

        private void Hyperlink_MouseLeave(object sender, MouseEventArgs e)
        {
            if (sender is Hyperlink hyperlink)
            {
                hyperlink.Foreground = new SolidColorBrush(Color.FromRgb(32, 190, 200));
            }
        }
    }
}