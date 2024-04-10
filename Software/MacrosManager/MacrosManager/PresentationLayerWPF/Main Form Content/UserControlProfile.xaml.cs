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

namespace PresentationLayerWPF.Main_Form_Content
{
    /// <summary>
    /// Interaction logic for UserControlProfile.xaml
    /// </summary>
    public partial class UserControlProfile : UserControl
    {
        public UserControlProfile()
        {
            InitializeComponent();
        }

        private void Image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            UserControlCustomerSupport userControl = new UserControlCustomerSupport();

            StackPanel loaderStackPanel = this.Parent as StackPanel;

            if (loaderStackPanel != null )
            {
                loaderStackPanel.Children.Clear();
                loaderStackPanel.Children.Add(userControl);
            }

        }
    }
}
