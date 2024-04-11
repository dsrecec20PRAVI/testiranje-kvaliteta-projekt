using BusinessLayer.Services;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PresentationLayerWPF.DebugScreens
{
    /// <summary>
    /// Interaction logic for UserControlUsers.xaml
    /// </summary>
    public partial class UserControlUsers : UserControl
    {
        public UserControlUsers()
        {
            InitializeComponent();
            LoadUsers();
        }

        private void LoadUsers()
        {
            var userService = new UserService();

            var users = userService.GetAll();
            dataGridUsers.ItemsSource = users;
        }

        private void btnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var userService = new UserService();

            User user= dataGridUsers.SelectedItem as User;

            userService.DeleteUser(user.id);

            LoadUsers();
        }
    }
}
