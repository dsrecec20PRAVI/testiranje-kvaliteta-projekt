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