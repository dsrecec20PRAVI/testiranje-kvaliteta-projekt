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
    /// Interaction logic for UserControlMeasuringUnit.xaml
    /// </summary>
    public partial class UserControlMeasuringUnit : UserControl
    {
        public UserControlMeasuringUnit()
        {
            InitializeComponent();
            LoadMeasuringUnits();
        }

        private void UserControl_Loaded(object sender, RoutedEventArgs e)
        {


            LoadMeasuringUnits();
        }

        private void btnDeleteMeasuringUnit_Click(object sender, RoutedEventArgs e)
        {
            var measuringUnitService = new MeasuringUnitService();

            var measuringUnit = dataGridMeasuringUnits.SelectedItem as MeasuringUnit;

            measuringUnitService.Delete(measuringUnit.id);
            LoadMeasuringUnits();
        }

        private void btnAddMeasuringUnit_Click(object sender, RoutedEventArgs e)
        {
            var measuringUnitService = new MeasuringUnitService();

            var measuringUnit = new MeasuringUnit
            {
                abbreviation = txtAbbreviation.Text,
                name = txtName.Text,
                id = int.Parse(txtId.Text),
            };

            measuringUnitService.Add(measuringUnit);

            LoadMeasuringUnits();
        }

        private void LoadMeasuringUnits()
        {
            var measuringUnitService = new MeasuringUnitService();
            var measuringUnits = measuringUnitService.GetAll();
            dataGridMeasuringUnits.ItemsSource = measuringUnits;
        }
    }
}
