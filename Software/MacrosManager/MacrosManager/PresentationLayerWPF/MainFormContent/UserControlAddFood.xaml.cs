using BusinessLayer;
using BusinessLayer.Exceptions;
using BusinessLayer.Services;
using DataLayer;
using DataLayer.Indexes;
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
using System.Xml.Linq;
using Patagames.Pdf.Net.Controls.Wpf;
using Patagames.Pdf.Net;

namespace PresentationLayerWPF.MainFormContent {
    /// <summary>
    /// Interaction logic for UserControlAddFood.xaml
    /// </summary>
    public partial class UserControlAddFood : UserControl {
        private List<TrackedItem> trackedItems;
        public ObservableCollection<ChosenTrackedItems> chosenTrackedItems = new ObservableCollection<ChosenTrackedItems>();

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
                    if (_amount != value) {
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


        public UserControlAddFood() {
            InitializeComponent();

            Loaded += UserControlAddFood_Loaded;

            this.DataContext = this;
            icChosenTrackedItems.ItemsSource = chosenTrackedItems;

            LoadTrackedItems();
            ReloadTrackedItemsCombobox();
        }

        private void UserControlAddFood_Loaded(object sender, RoutedEventArgs e)
        {
            this.Focus();
        }

        /// <summary>
        /// Loads tracked items into the tracked items combobox. (vdraganic21)
        /// </summary>
        /// <author>dsrecec20</author>
        private void LoadTrackedItems() {
            var trackedItemsService = new TrackedItemService();
            trackedItems = trackedItemsService.GetAll();
        }

        /// <summary>
        /// Reloads the tracked items combobox with tracked items, excluding those which are already used. (vdraganic21)
        /// </summary>
        /// 
        private void ReloadTrackedItemsCombobox() {
            var itemsToShow = trackedItems.Except(chosenTrackedItems.Select(vm => vm.TrackedItem));

            cbTrackedItems.ItemsSource = itemsToShow;
            cbTrackedItems.SelectedIndex = 0;

            if (itemsToShow.Count() == 0) {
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
        /// Handles the click event for adding a new food entry.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        /// <author>dsrecec20</author>
        private void btnAddFood_Click(object sender, RoutedEventArgs e) {
            try {
                FoodService foodService = new FoodService();
                NutrientFoodAssociationService nutrientFoodAssociationService = new NutrientFoodAssociationService();

                if (CheckExistingFood(foodService, txtFoodName.Text)) {
                    MessageBox.Show("Food with this name already exists");
                    return;
                }

                List<NutrientFoodAssociation> nutrientFoodAssociations = CreateNutrientFoodAssociations();

                if (nutrientFoodAssociations.Any()) {
                    bool isLiquidChecked = isLiquid.IsChecked.HasValue && isLiquid.IsChecked.Value;

                    AddNewFood(foodService, txtFoodName.Text, txtDescription.Text, isLiquidChecked);

                    AddNutrientFoodAssociations(nutrientFoodAssociationService, nutrientFoodAssociations);
                }
            } catch (Exception ex) {
                HandleException("Undefined error has occurred when trying to enter food", ex);
            } finally {
                SetBiometricMessage("Food successfully added!", Brushes.Blue);
            }
        }

        private bool CheckExistingFood(FoodService foodService, string foodName) {
            try {
                return foodService.Exists(foodName);
            } catch (FoodServiceException ex) {
                HandleException("Error checking existing food", ex);
                return false;
            }
        }

        private List<NutrientFoodAssociation> CreateNutrientFoodAssociations() {
            List<NutrientFoodAssociation> nutrientFoodAssociations = new List<NutrientFoodAssociation>();
            foreach (var item in chosenTrackedItems) {
                if (item.TrackedItem != null) {
                    nutrientFoodAssociations.Add(new NutrientFoodAssociation {
                        idFood = IndexManager.GetNextId<Food>(),
                        idTrackedItem = item.TrackedItem.id,
                        amount = (decimal?)item.Amount
                    });
                }
            }
            return nutrientFoodAssociations;
        }

        private void AddNewFood(FoodService foodService, string foodName, string description, bool isLiquidChecked) {
            try {
                foodService.Add(new Food {
                    name = foodName,
                    description = description,
                    isLiquid = isLiquidChecked,
                    isverified = false,
                });
            } catch (FoodServiceException ex) {
                HandleException("Error while adding food", ex);
            }
        }

        private void AddNutrientFoodAssociations(NutrientFoodAssociationService nutrientFoodAssociationService, List<NutrientFoodAssociation> nutrientFoodAssociations) {
            try {
                nutrientFoodAssociationService.AddRange(nutrientFoodAssociations);
            } catch (NutrientFoodAssociationServiceException ex) {
                HandleException("Error adding nutrient-food associations", ex);
            }
        }
        
        /// <summary>
        /// Handles exceptions by displaying an error message box with the specified error details.
        /// </summary>
        /// <param name="errorMessage">The custom error message to display.</param>
        /// <param name="ex">The exception object containing details about the error.</param>
        private void HandleException(string errorMessage, Exception ex) {
            MessageBox.Show($"{errorMessage}\nError: {ex.Message}");
        }
        /// <summary>
        /// Sets a message in the biometric message label with the specified content and text color.
        /// </summary>
        /// <param name="message">The message to be displayed in the label.</param>
        /// <param name="color">The text color of the message.</param>
        private void SetBiometricMessage(string message, Brush color) {
            lblMessage.Content = message;
            lblMessage.Foreground = color;
        }
        /// <summary>
        /// Handles the click event for removing a tracked item from the ViewModel list and reloads the combobox.
        /// </summary>
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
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
        /// <param name="sender">The object that raised the event.</param>
        /// <param name="e">The event arguments.</param>
        private void ResetContent(object sender, MouseButtonEventArgs e) {
            chosenTrackedItems.Clear();
            ReloadTrackedItemsCombobox();
        }

        private void UserControlAddFood_PreviewKeyDown(object sender, KeyEventArgs e)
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
                string resourcesPath = System.IO.Path.Combine(appDirectory, "Resources", fileName);
                string filePath = System.IO.Path.Combine(resourcesPath);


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
    }
}