using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Repositories;
using EntityLayer.Singletons;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
using Patagames.Pdf.Net.Controls.Wpf;
using Patagames.Pdf.Net;
using PresentationLayerWPF.PDFHelper;

namespace PresentationLayerWPF.MainFormContent {
    /// <summary>
    /// Interaction logic for UserControlAddLog.xaml
    /// </summary>
    /// <author>dsrecec20</author>
    public partial class UserControlAddLog : UserControl {
        /// <summary>
        /// Initializes a new instance of the UserControlAddLog class.
        /// </summary>
        /// <author>dsrecec20</author>
        public UserControlAddLog() {
            intakeLogService = new IntakeLogService();
            intakeTypeService = new IntakeTypeService();
            idIntakeType = intakeTypeService
                .GetAll()
                .Where(type => type.type == "Custom log")
                .Select(type => type.id)
                .FirstOrDefault();
            InitializeComponent();


            this.DataContext = this;
            icChosenTrackedItems.ItemsSource = chosenTrackedItems;

            LoadTrackedItems();
            ReloadTrackedItemsCombobox();
        }

        private void btnAddFood_Click(object sender, RoutedEventArgs e) {

        }

        private List<TrackedItem> trackedItems;
        private ObservableCollection<ChosenTrackedItems> chosenTrackedItems = new ObservableCollection<ChosenTrackedItems>();
        private IntakeLogService intakeLogService;
        private IntakeTypeService intakeTypeService;
        private int idIntakeType;

        /// <summary>
        /// Represents a ViewModel for chosen tracked items.
        /// </summary>
        /// <author>dsrecec20</author>
        public class ChosenTrackedItems : INotifyPropertyChanged {
            private TrackedItem _trackedItem;
            public TrackedItem TrackedItem {
                get { return _trackedItem; }
                set {
                    if (_trackedItem != value) {
                        _trackedItem = value;
                        OnPropertyChanged(nameof(TrackedItem));
                    }
                }
            }

            private double _amount;
            public double Amount {
                get { return _amount; }
                set {
                    if (Math.Abs(_amount - value) > double.Epsilon) {
                        _amount = value;
                        OnPropertyChanged(nameof(Amount));
                    }
                }
            }

            public event PropertyChangedEventHandler PropertyChanged;

            protected virtual void OnPropertyChanged(string propertyName) {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
            }
        }


        /// <summary>
        /// Loads tracked items into the tracked items combobox. (vdraganic21)
        /// </summary>
        /// <author>dsrecec20</author>
        private void LoadTrackedItems() {
            var trackedItemsService = new TrackedItemService();
            trackedItems = trackedItemsService.GetAll();

            // Remove items that contain the names "Water" and "Calories"
            trackedItems = trackedItems
                .Where(item => !item.name.Contains("Water") && !item.name.Contains("Calories"))
                .ToList();
        }

        /// <summary>
        /// Reloads the tracked items combobox with tracked items, excluding those which are already used. (vdraganic21)
        /// </summary>
        /// <author>dsrecec20</author>
        private void ReloadTrackedItemsCombobox() {
            var itemsToShow = trackedItems.Except(chosenTrackedItems.Select(vm => vm.TrackedItem));

            cbTrackedItems.ItemsSource = itemsToShow;
            cbTrackedItems.SelectedIndex = 0;

            if (!itemsToShow.Any()) {
                cbTrackedItems.IsEnabled = false;
                return;
            }
            cbTrackedItems.IsEnabled = true;
        }

        /// <summary>
        /// Adds the selected tracked item to the trackedItemViewModels list and reloads the combobox. (vdraganic21)
        /// </summary>
        /// <author>dsrecec20</author>
        private void btnAddTrackedItem_Click(object sender, RoutedEventArgs e) {
            var selectedItem = cbTrackedItems.SelectedItem as TrackedItem;
            if (selectedItem == null) return;

            var newViewModel = new ChosenTrackedItems {
                TrackedItem = selectedItem,
                Amount = 0
            };

            chosenTrackedItems.Add(newViewModel);
            ReloadTrackedItemsCombobox();
            icChosenTrackedItems.ItemsSource = chosenTrackedItems;

        }
        /// <summary>
        /// Handles the click event for removing a tracked item from the ViewModel list and reloads the combobox.
        /// </summary>
        /// <author>dsrecec20</author>
        private void btnRemoveTrackedItem_Click(object sender, RoutedEventArgs e) {
            var dataContext = ((FrameworkElement)sender).DataContext;

            if (dataContext is ChosenTrackedItems viewModel) {

                var trackedItem = viewModel.TrackedItem;

                if (trackedItem != null) {
                    chosenTrackedItems.Remove(viewModel);
                    ReloadTrackedItemsCombobox();
                }
            }
        }
        /// <summary>
        /// Resets the content by clearing the chosen tracked items and reloading the combobox.
        /// </summary>
        private void ResetContent(object sender, MouseButtonEventArgs e) {
            chosenTrackedItems.Clear();
            ReloadTrackedItemsCombobox();
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        /// <author>dsrecec20</author>
        private async void btnAddToLog_Click(object sender, RoutedEventArgs e) {
            try {
                var userId = LoggedUserSingleton.Instance.User.id;

                if (idIntakeType < 0) {
                    MessageBox.Show("Hold on quickly while we try to fix the intake type");
                    return;
                }

                var intakeLogs = CreateIntakeLogs();

                if (intakeLogs.Count == 0) {
                    return;
                }

                await intakeLogService.AddMultipleAsync(intakeLogs);

                MessageBox.Show("Successfully added macro log");
            } catch (IntakeLogServiceException ex) {
                MessageBox.Show(ex.Message);
            } catch (IntakeTypeServiceException ex) {
                MessageBox.Show(ex.Message);
            } catch (Exception ex) {
                MessageBox.Show(ex.Message);
            }
        }

        private List<IntakeLog> CreateIntakeLogs() {
            var userId = LoggedUserSingleton.Instance.User.id;

            var intakeLogs = chosenTrackedItems
                .Select(chosenTrackedItem => {
                    if (!double.TryParse(chosenTrackedItem.Amount.ToString(), out var amount)) {
                        MessageBox.Show("Please enter a valid numeric amount.");
                        return null;
                    }

                    return new IntakeLog {
                        amount = (decimal)amount,
                        intakeTime = DateTime.Now,
                        idTrackedItem = chosenTrackedItem.TrackedItem.id,
                        idUser = userId,
                        idIntakeType = idIntakeType
                    };
                })
                .Where(intakeLog => intakeLog != null)
                .ToList();

            return intakeLogs;
        }

        private void UserControlAddLog_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.F1)
            {
                PdfFileManager.OpenPdf("MacrosManagerLog.pdf");
            }
        }
    }
}
