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
    /// Interaction logic for UserControlIntakeType.xaml
    /// </summary>
    public partial class UserControlIntakeType : UserControl
    {
        public UserControlIntakeType()
        {
            InitializeComponent();
            LoadIntakeTypes();
        }

        private void btnAddIntakeType_Click(object sender, RoutedEventArgs e)
        {
            var intakeTypeService = new IntakeTypeService();

            IntakeType intakeType = new IntakeType
            {
                type = txtIntakeTypeName.Text,
            };

            intakeTypeService.Add(intakeType);

            LoadIntakeTypes();
        }

        private void btnDeleteIntakeType_Click(object sender, RoutedEventArgs e)
        {
            var intakeTypeService = new IntakeTypeService();

            IntakeType intakeType = dataGridIntakeTypes.SelectedItem as IntakeType;

            intakeTypeService.Delete(intakeType.id);

            LoadIntakeTypes();
        }

        private void LoadIntakeTypes()
        {
            var intakeTypeService = new IntakeTypeService();
            var intakeTypes = intakeTypeService.GetAll();
            dataGridIntakeTypes.ItemsSource = intakeTypes;
        }
    }
}
