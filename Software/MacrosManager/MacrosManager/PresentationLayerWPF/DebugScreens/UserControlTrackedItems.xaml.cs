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
    /// Interaction logic for UserControlTrackedItems.xaml
    /// </summary>
    public partial class UserControlTrackedItems : UserControl
    {
        public UserControlTrackedItems()
        {
            InitializeComponent();
            LoadTrackedItems();
        }

        private void btnAddTrackedItem_Click(object sender, RoutedEventArgs e)
        {
            var trackedItemService = new TrackedItemService();

            TrackedItem item = new TrackedItem
            {
                name = txtTrackedItemName.Text,
                color = txtColor.Text,
                idMeasuringUnit = (cmbTrackedItemMeasuringUnit.SelectedItem as MeasuringUnit).id
            };

            trackedItemService.Add(item);

            LoadTrackedItems();
        }

        private void btnDeleteTrackedItem_Click(object sender, RoutedEventArgs e)
        {
            var trackedItemService = new TrackedItemService();

            TrackedItem item = dataGridTrackedItems.SelectedItem as TrackedItem;

            trackedItemService.Delete(item.id);

            LoadTrackedItems();
        }

        private void LoadTrackedItems()
        {
            var trackedItemService = new TrackedItemService();
            var measuringUnitService = new MeasuringUnitService();

            var trackedItems = trackedItemService.GetAll();
            dataGridTrackedItems.ItemsSource = trackedItems;

            var measuringUnits = measuringUnitService.GetAll();
            cmbTrackedItemMeasuringUnit.ItemsSource = measuringUnits;
            cmbTrackedItemMeasuringUnit.SelectedIndex = 0;
        }
    }
}
